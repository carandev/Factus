using System.Net;
using System.Net.Http.Json;

namespace Factus.SDK.Tests.TestHelpers;

public class FakeHttpMessageHandlerTests
{
    [Fact]
    public async Task SendAsync_PostWithJsonBody_CapturesSerializedBody()
    {
        var handler = FakeHttpMessageHandler.Returning(HttpStatusCode.OK, "{}");
        var client = new HttpClient(handler) { BaseAddress = new Uri("https://example.test") };

        await client.PostAsJsonAsync("/x", new { reference_code = "ABC-1" });

        Assert.Single(handler.RequestBodies);
        Assert.Contains("ABC-1", handler.RequestBodies[0]);
    }

    [Fact]
    public async Task SendAsync_GetWithNoBody_CapturesNullBody()
    {
        var handler = FakeHttpMessageHandler.Returning(HttpStatusCode.OK, "{}");
        var client = new HttpClient(handler) { BaseAddress = new Uri("https://example.test") };

        await client.GetAsync("/x");

        Assert.Single(handler.RequestBodies);
        Assert.Null(handler.RequestBodies[0]);
    }
}
