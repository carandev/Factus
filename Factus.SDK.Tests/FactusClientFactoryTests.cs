using System.Collections.Concurrent;
using System.Net;
using Factus.SDK.Contracts;
using Factus.SDK.Exceptions;
using Factus.SDK.Helpers;
using Factus.SDK.Utils;
using Microsoft.Extensions.DependencyInjection;

namespace Factus.SDK.Tests;

public class FactusClientFactoryTests
{
    /// <summary>Servidor falso: entrega un token por usuario y registra con cuál llega cada petición.</summary>
    private sealed class Server : HttpMessageHandler
    {
        public TimeSpan Delay { get; init; } = TimeSpan.FromMilliseconds(20);

        public ConcurrentQueue<string> Logins { get; } = [];
        public ConcurrentQueue<(string Host, string? Token)> Calls { get; } = [];

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (request.RequestUri!.AbsolutePath != "/oauth/token")
            {
                Calls.Enqueue((request.RequestUri.Host, request.Headers.Authorization?.Parameter));
                return Json(HttpStatusCode.OK, "{}");
            }

            var fields = new Dictionary<string, string>();
            foreach (var part in (MultipartFormDataContent)request.Content!)
                fields[part.Headers.ContentDisposition!.Name!.Trim('"')] = await part.ReadAsStringAsync(cancellationToken);

            Logins.Enqueue(fields["username"]);
            await Task.Delay(Delay, cancellationToken);

            return fields["password"] == "mala"
                ? Json(HttpStatusCode.Unauthorized, """{"error":"invalid_grant","message":"Credenciales inválidas"}""")
                : Json(HttpStatusCode.OK, $$"""{"access_token":"{{fields["username"]}}-{{fields["password"]}}","expires_in":3600}""");
        }

        private static HttpResponseMessage Json(HttpStatusCode status, string body) => new(status) { Content = new StringContent(body) };
    }

    private static FactusOptions Account(string user, string password = "clave", string url = "https://uno.test") => new()
    {
        BaseUrl = url,
        ClientId = "id",
        ClientSecret = "secreto",
        Username = user,
        Password = password
    };

    private static ServiceProvider Build(Server server, Action<IServiceCollection>? configure = null)
    {
        var services = new ServiceCollection();
        services.AddFactusSdk();
        services.AddHttpClient(ServiceCollectionExtensions.HttpClientName).ConfigurePrimaryHttpMessageHandler(() => server);
        configure?.Invoke(services);
        return services.BuildServiceProvider();
    }

    [Fact]
    public async Task Create_ConcurrentAccounts_NeverShareTokens()
    {
        var server = new Server();
        using var provider = Build(server);
        var factory = provider.GetRequiredService<IFactusClientFactory>();

        await Task.WhenAll(Enumerable.Range(0, 60).Select(i =>
            factory.Create(Account($"empresa{i % 3}", url: $"https://empresa{i % 3}.test")).Company.GetCompanyAsync()));

        Assert.Equal(60, server.Calls.Count);
        Assert.All(server.Calls, call => Assert.Equal(call.Host.Replace(".test", "-clave"), call.Token));
        Assert.Equal(["empresa0", "empresa1", "empresa2"], server.Logins.Order());
    }

    [Fact]
    public async Task Create_ChangedPassword_RequestsNewToken()
    {
        var server = new Server();
        using var provider = Build(server);
        var factory = provider.GetRequiredService<IFactusClientFactory>();

        await factory.Create(Account("ana", "vieja")).Company.GetCompanyAsync();
        await factory.Create(Account("ana", "nueva")).Company.GetCompanyAsync();

        Assert.Equal(["ana-vieja", "ana-nueva"], server.Calls.Select(c => c.Token));
    }

    [Fact]
    public async Task Create_CopiesAccount()
    {
        var server = new Server();
        using var provider = Build(server);
        var account = Account("ana");
        var client = provider.GetRequiredService<IFactusClientFactory>().Create(account);

        account.Username = "otro";
        await client.Company.GetCompanyAsync();

        Assert.Equal("ana-clave", Assert.Single(server.Calls).Token);
    }

    [Fact]
    public async Task InvalidCredentials_ThrowAuthenticationException_WithoutAffectingOtherAccounts()
    {
        var server = new Server();
        using var provider = Build(server);
        var factory = provider.GetRequiredService<IFactusClientFactory>();

        var error = await Assert.ThrowsAsync<FactusAuthenticationException>(
            () => factory.Create(Account("ana", "mala")).Company.GetCompanyAsync());
        await factory.Create(Account("luis")).Company.GetCompanyAsync();

        Assert.Equal(HttpStatusCode.Unauthorized, error.StatusCode);
        Assert.Equal("Credenciales inválidas", error.ApiMessage);
        Assert.Equal("luis-clave", Assert.Single(server.Calls).Token);
    }

    [Fact]
    public void Create_IncompleteAccount_NamesMissingFieldsOnly()
    {
        using var provider = Build(new Server());
        var factory = provider.GetRequiredService<IFactusClientFactory>();
        var account = Account("ana");
        account.ClientSecret = " ";

        var error = Assert.Throws<ArgumentException>(() => factory.Create(account));

        Assert.Contains("ClientSecret", error.Message);
        Assert.DoesNotContain("Username", error.Message);
        Assert.Throws<ArgumentException>(() => factory.Create(Account("ana", url: "no-es-url")));
        Assert.Throws<ArgumentException>(() => factory.Create(Account("ana", url: "ftp://uno.test")));
    }

    [Fact]
    public async Task DefaultAccount_SharesTokenAcrossInjectedClients_AndKeepsFactoryAvailable()
    {
        var server = new Server();
        using var provider = Build(server, services => services.AddFactusSdk(options =>
        {
            var account = Account("principal");
            (options.BaseUrl, options.ClientId, options.ClientSecret, options.Username, options.Password) =
                (account.BaseUrl, account.ClientId, account.ClientSecret, account.Username, account.Password);
        }));

        await provider.GetRequiredService<IFactusCompanyClient>().GetCompanyAsync();
        await provider.GetRequiredService<IFactusClient>().Subscription.GetSubscriptionAsync();
        await provider.GetRequiredService<IFactusClientFactory>().Create(Account("otra")).Company.GetCompanyAsync();

        Assert.Equal(["principal-clave", "principal-clave", "otra-clave"], server.Calls.Select(c => c.Token));
        Assert.Equal(["principal", "otra"], server.Logins);
    }

    [Fact]
    public void DefaultAccount_RegistersEveryClient()
    {
        var services = new ServiceCollection();
        services.AddFactusSdk(options => (options.ClientId, options.ClientSecret, options.Username, options.Password) = ("id", "secreto", "u", "c"));
        using var provider = services.BuildServiceProvider();

        foreach (var property in typeof(IFactusClient).GetProperties())
            Assert.NotNull(provider.GetRequiredService(property.PropertyType));
    }

    [Fact]
    public async Task HttpClientConfiguration_AppliesToSdkClients()
    {
        var server = new Server { Delay = Timeout.InfiniteTimeSpan };
        using var provider = Build(server, services => services
            .AddHttpClient(ServiceCollectionExtensions.HttpClientName)
            .ConfigureHttpClient(http => http.Timeout = TimeSpan.FromMilliseconds(50)));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => provider.GetRequiredService<IFactusClientFactory>().Create(Account("ana")).Company.GetCompanyAsync());
    }
}
