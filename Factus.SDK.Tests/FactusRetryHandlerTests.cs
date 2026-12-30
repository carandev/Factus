using System.Net;
using System.Net.Http.Headers;
using Factus.SDK.Contracts;
using Factus.SDK.Exceptions;
using Factus.SDK.Helpers;
using Factus.SDK.Models.Invoices;
using Factus.SDK.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;

namespace Factus.SDK.Tests;

public class FactusRetryHandlerTests
{
    /// <summary>Entrega el token y responde a lo demás según el número de intento, desde 1.</summary>
    private static (IFactusClient Client, Func<int> Attempts) Build(Func<int, HttpResponseMessage> respond)
    {
        var attempts = 0;
        var handler = new FakeHttpMessageHandler(request => request.RequestUri!.AbsolutePath == "/oauth/token"
            ? new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("""{"access_token":"t","expires_in":3600}""") }
            : respond(++attempts));

        var services = new ServiceCollection();
        services.AddFactusSdk(options => (options.ClientId, options.ClientSecret, options.Username, options.Password) = ("id", "secreto", "u", "c"));
        services.AddHttpClient(ServiceCollectionExtensions.HttpClientName).ConfigurePrimaryHttpMessageHandler(() => handler);

        return (services.BuildServiceProvider().GetRequiredService<IFactusClient>(), () => attempts);
    }

    private static HttpResponseMessage Respond(HttpStatusCode status, int? retryAfterSeconds = 0)
    {
        var response = new HttpResponseMessage(status) { Content = new StringContent("{}") };
        if (retryAfterSeconds is { } seconds)
            response.Headers.RetryAfter = new RetryConditionHeaderValue(TimeSpan.FromSeconds(seconds));
        return response;
    }

    [Fact]
    public async Task Query_RecoversFromTransientErrors()
    {
        var (client, attempts) = Build(n => n switch
        {
            1 => Respond(HttpStatusCode.ServiceUnavailable),
            2 => throw new HttpRequestException("conexión cortada"),
            _ => Respond(HttpStatusCode.OK)
        });

        Assert.NotNull(await client.Invoices.GetInvoiceAsync("SETP1"));
        Assert.Equal(3, attempts());
    }

    [Fact]
    public async Task Query_GivesUpAfterTwoRetries()
    {
        var (client, attempts) = Build(_ => Respond(HttpStatusCode.TooManyRequests));

        var error = await Assert.ThrowsAsync<FactusApiException>(() => client.Invoices.GetInvoiceAsync("SETP1"));

        Assert.Equal(HttpStatusCode.TooManyRequests, error.StatusCode);
        Assert.Equal(3, attempts());
    }

    [Theory]
    [InlineData(HttpStatusCode.NotFound, 0)]
    [InlineData(HttpStatusCode.InternalServerError, 0)]
    [InlineData(HttpStatusCode.TooManyRequests, 60)]
    public async Task Query_DoesNotRetry_WhenItWouldNotHelp(HttpStatusCode status, int retryAfter)
    {
        var (client, attempts) = Build(_ => Respond(status, retryAfter));

        await Assert.ThrowsAsync<FactusApiException>(() => client.Invoices.GetInvoiceAsync("SETP1"));

        Assert.Equal(1, attempts());
    }

    [Fact]
    public async Task Changes_AreNeverRepeated()
    {
        var (client, attempts) = Build(_ => Respond(HttpStatusCode.ServiceUnavailable));

        await Assert.ThrowsAsync<FactusApiException>(() => client.Invoices.CreateInvoiceAsync(new CreateInvoiceRequest()));
        Assert.Equal(1, attempts());

        await Assert.ThrowsAsync<FactusApiException>(() => client.Invoices.DeleteInvoiceAsync("REF-1"));
        Assert.Equal(2, attempts());
    }

    [Fact]
    public async Task Creation_IsNotRepeated_WhenConnectionDrops()
    {
        var (client, attempts) = Build(_ => throw new HttpRequestException("conexión cortada"));

        await Assert.ThrowsAsync<HttpRequestException>(() => client.Invoices.CreateInvoiceAsync(new CreateInvoiceRequest()));

        Assert.Equal(1, attempts());
    }
}
