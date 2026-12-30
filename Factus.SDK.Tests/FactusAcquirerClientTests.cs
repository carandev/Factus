using System.Net;
using Factus.SDK.Clients;
using Factus.SDK.Tests.TestHelpers;

namespace Factus.SDK.Tests;

public class FactusAcquirerClientTests
{
    private static FactusAcquirerClient BuildClient(FakeHttpMessageHandler handler)
    {
        var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://example.test") };
        return new FactusAcquirerClient(httpClient);
    }

    [Fact]
    public async Task GetAcquirerAsync_GetsFromDianAcquirerRouteWithQueryParams()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"Solicitud exitosa\",\"data\":{\"name\":\"Alan Turing\",\"email\":\"alan@example.com\"}}");
        var client = BuildClient(handler);

        var result = await client.GetAcquirerAsync("13", "1234567890");

        Assert.Equal(HttpMethod.Get, handler.Requests[0].Method);
        Assert.Equal("/v2/dian/acquirer", handler.Requests[0].RequestUri!.AbsolutePath);
        Assert.Equal(
            "identification_document_code=13&identification_number=1234567890",
            handler.Requests[0].RequestUri!.Query.TrimStart('?'));
        Assert.Equal("Alan Turing", result!.Data.Name);
        Assert.Equal("alan@example.com", result.Data.Email);
    }

    [Fact]
    public async Task GetAcquirerAsync_EscapesQueryParams()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"Solicitud exitosa\",\"data\":{\"name\":\"X\",\"email\":\"x@x.com\"}}");
        var client = BuildClient(handler);

        await client.GetAcquirerAsync("1&3", "123 456");

        Assert.Equal(
            "identification_document_code=1%263&identification_number=123%20456",
            handler.Requests[0].RequestUri!.Query.TrimStart('?'));
    }
}
