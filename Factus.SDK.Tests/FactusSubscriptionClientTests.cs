using System.Net;
using Factus.SDK.Clients;
using Factus.SDK.Tests.TestHelpers;

namespace Factus.SDK.Tests;

public class FactusSubscriptionClientTests
{
    private static FactusSubscriptionClient BuildClient(FakeHttpMessageHandler handler)
    {
        var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://example.test") };
        return new FactusSubscriptionClient(httpClient);
    }

    [Fact]
    public async Task GetSubscriptionAsync_GetsFromSubscriptionsRoute()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"Solicitud exitosa\",\"data\":{\"plan\":\"premium\"}}");
        var client = BuildClient(handler);

        var result = await client.GetSubscriptionAsync();

        Assert.Equal(HttpMethod.Get, handler.Requests[0].Method);
        Assert.Equal("/v2/subscriptions", handler.Requests[0].RequestUri!.AbsolutePath);
        Assert.Equal("OK", result!.Status);
        Assert.Equal("premium", result.Data!.Value.GetProperty("plan").GetString());
    }
}
