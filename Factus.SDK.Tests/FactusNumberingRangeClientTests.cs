using Factus.SDK.Exceptions;
using System.Net;
using Factus.SDK.Clients;
using Factus.SDK.Models.NumberingRanges;
using Factus.SDK.Tests.TestHelpers;

namespace Factus.SDK.Tests;

public class FactusNumberingRangeClientTests
{
    private static FactusNumberingRangeClient BuildClient(FakeHttpMessageHandler handler)
    {
        var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://example.test") };
        return new FactusNumberingRangeClient(httpClient);
    }

    [Fact]
    public async Task CreateInvoiceRangeAsync_PostsToNumberingRanges()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"data\":{\"id\":\"1\",\"document\":\"01\",\"prefix\":\"FE\",\"current\":\"1\",\"is_expired\":0,\"is_active\":1}}");
        var client = BuildClient(handler);
        var request = new CreateNumberingRangeRequest
        {
            Document = "01",
            Prefix = "FE",
            ResolutionNumber = "RES-1",
            Current = "1"
        };

        var response = await client.CreateInvoiceRangeAsync(request);

        Assert.Equal(HttpMethod.Post, handler.Requests[0].Method);
        Assert.Equal("/v2/numbering-ranges", handler.Requests[0].RequestUri!.AbsolutePath);
        Assert.Contains("\"resolution_number\":\"RES-1\"", handler.RequestBodies[0]);
        Assert.False(response!.Data!.IsExpired);
        Assert.True(response.Data.IsActive);
    }

    [Fact]
    public async Task CreateInvoiceRangeAsync_AcceptsNumericCurrentAndBooleanFlags()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"data\":{\"id\":\"1\",\"document\":\"01\",\"prefix\":\"FE\",\"current\":50,\"is_expired\":false,\"is_active\":true}}");
        var client = BuildClient(handler);

        var response = await client.CreateInvoiceRangeAsync(new CreateNumberingRangeRequest());

        Assert.Equal("50", response!.Data!.Current);
        Assert.False(response.Data.IsExpired);
        Assert.True(response.Data.IsActive);
    }

    [Fact]
    public async Task DeleteInvoiceRangeAsync_DeletesFromNumberingRangesById()
    {
        var handler = FakeHttpMessageHandler.Returning(HttpStatusCode.OK, "{\"status\":\"OK\",\"message\":\"ok\"}");
        var client = BuildClient(handler);

        await client.DeleteInvoiceRangeAsync("42");

        Assert.Equal(HttpMethod.Delete, handler.Requests[0].Method);
        Assert.Equal("/v2/numbering-ranges/42", handler.Requests[0].RequestUri!.AbsolutePath);
    }

    [Fact]
    public async Task GetInvoiceRangeAsync_GetsFromNumberingRangesById()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"data\":{\"id\":\"42\",\"document\":\"01\",\"prefix\":\"FE\"}}");
        var client = BuildClient(handler);

        var response = await client.GetInvoiceRangeAsync("42");

        Assert.Equal("/v2/numbering-ranges/42", handler.Requests[0].RequestUri!.AbsolutePath);
        Assert.Equal("42", response!.Data!.Id);
    }

    [Fact]
    public async Task GetInvoiceRangesAsync_BuildsQueryStringFromFilter()
    {
        var handler = FakeHttpMessageHandler.Returning(HttpStatusCode.OK, "{\"data\":{\"data\":[]}}");
        var client = BuildClient(handler);
        var filter = new FactusNumberingRangeListFilter { IsActive = true, Document = "01" };

        await client.GetInvoiceRangesAsync(filter);

        var uri = handler.Requests[0].RequestUri!;
        Assert.Equal("/v2/numbering-ranges", uri.AbsolutePath);
        Assert.Contains("filter[is_active]=1", uri.Query);
        Assert.Contains("filter[document]=01", uri.Query);
    }

    [Fact]
    public async Task GetSoftwareAssociatedRangesAsync_GetsFromDianRoute()
    {
        var handler = FakeHttpMessageHandler.Returning(HttpStatusCode.OK, "{\"data\":[]}");
        var client = BuildClient(handler);

        await client.GetSoftwareAssociatedRangesAsync();

        Assert.Equal("/v2/numbering-ranges/dian", handler.Requests[0].RequestUri!.AbsolutePath);
    }

    [Fact]
    public async Task ToggleInvoiceRangeStatusAsync_PatchesToggleStatusRouteWithNoBody()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"data\":{\"id\":\"1\",\"document\":\"01\",\"prefix\":\"FE\",\"is_active\":false}}");
        var client = BuildClient(handler);

        var response = await client.ToggleInvoiceRangeStatusAsync("1");

        Assert.Equal(HttpMethod.Patch, handler.Requests[0].Method);
        Assert.Equal("/v2/numbering-ranges/1/toggle-status", handler.Requests[0].RequestUri!.AbsolutePath);
        Assert.False(response!.Data!.IsActive);
    }

    [Fact]
    public async Task UpdateInvoiceRangeConsecutiveAsync_PatchesCurrentRouteWithBody()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"data\":{\"id\":\"1\",\"document\":\"01\",\"prefix\":\"FE\",\"current\":\"50\"}}");
        var client = BuildClient(handler);

        await client.UpdateInvoiceRangeConsecutiveAsync("1", new UpdateNumberingRangeConsecutiveRequest { Current = 50 });

        Assert.Equal(HttpMethod.Patch, handler.Requests[0].Method);
        Assert.Equal("/v2/numbering-ranges/1/current", handler.Requests[0].RequestUri!.AbsolutePath);
        Assert.Contains("\"current\":50", handler.RequestBodies[0]);
    }

    [Fact]
    public async Task CreatePayrollRangeAsync_PostsToPayrollNumberingRanges()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"data\":{\"id\":\"123\",\"document\":\"047\",\"prefix\":\"NOM\",\"current\":\"1\",\"is_active\":1}}");
        var client = BuildClient(handler);
        var request = new CreatePayrollNumberingRangeRequest { Document = "047", Prefix = "NOM", Current = "1" };

        var response = await client.CreatePayrollRangeAsync(request);

        Assert.Equal(HttpMethod.Post, handler.Requests[0].Method);
        Assert.Equal("/v2/numbering-ranges/payrolls", handler.Requests[0].RequestUri!.AbsolutePath);
        Assert.Equal("123", response!.Data!.Id);
        Assert.True(response.Data.IsActive);
    }

    [Fact]
    public async Task CreatePayrollRangeAsync_AcceptsNumericId()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"data\":{\"id\":123,\"document\":\"047\",\"prefix\":\"NOM\",\"current\":\"1\",\"is_active\":1}}");
        var client = BuildClient(handler);

        var response = await client.CreatePayrollRangeAsync(new CreatePayrollNumberingRangeRequest());

        Assert.Equal("123", response!.Data!.Id);
    }

    [Fact]
    public async Task DeletePayrollRangeAsync_DeletesFromPayrollRoute()
    {
        var handler = FakeHttpMessageHandler.Returning(HttpStatusCode.OK, "{\"status\":\"OK\",\"message\":\"ok\"}");
        var client = BuildClient(handler);

        await client.DeletePayrollRangeAsync("9");

        Assert.Equal("/v2/numbering-ranges/payrolls/9", handler.Requests[0].RequestUri!.AbsolutePath);
    }

    [Fact]
    public async Task GetPayrollRangeAsync_GetsFromPayrollRouteById()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"data\":{\"id\":\"9\",\"document\":\"047\",\"prefix\":\"NOM\"}}");
        var client = BuildClient(handler);

        var response = await client.GetPayrollRangeAsync("9");

        Assert.Equal("/v2/numbering-ranges/payrolls/9", handler.Requests[0].RequestUri!.AbsolutePath);
        Assert.Equal("9", response!.Data!.Id);
    }

    [Fact]
    public async Task GetPayrollRangesAsync_BuildsQueryStringWithPageAndFilter()
    {
        var handler = FakeHttpMessageHandler.Returning(HttpStatusCode.OK, "{\"data\":{\"data\":[]}}");
        var client = BuildClient(handler);
        var filter = new FactusPayrollNumberingRangeListFilter { IsEnabled = true };

        await client.GetPayrollRangesAsync(filter, page: 3);

        var uri = handler.Requests[0].RequestUri!;
        Assert.Equal("/v2/numbering-ranges/payrolls", uri.AbsolutePath);
        Assert.Contains("page=3", uri.Query);
        Assert.Contains("filter[is_enabled]=true", uri.Query);
    }

    [Fact]
    public async Task TogglePayrollRangeStatusAsync_PatchesToggleStatusRoute()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"data\":{\"id\":\"9\",\"document\":\"047\",\"prefix\":\"NOM\",\"is_active\":0}}");
        var client = BuildClient(handler);

        var response = await client.TogglePayrollRangeStatusAsync("9");

        Assert.Equal(HttpMethod.Patch, handler.Requests[0].Method);
        Assert.Equal("/v2/numbering-ranges/payrolls/9/toggle-status", handler.Requests[0].RequestUri!.AbsolutePath);
        Assert.False(response!.Data!.IsActive);
    }

    [Fact]
    public async Task UpdatePayrollRangeConsecutiveAsync_PatchesCurrentRouteWithBody()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"data\":{\"id\":\"9\",\"document\":\"047\",\"prefix\":\"NOM\",\"current\":\"5\"}}");
        var client = BuildClient(handler);

        await client.UpdatePayrollRangeConsecutiveAsync("9", new UpdateNumberingRangeConsecutiveRequest { Current = 5 });

        Assert.Equal("/v2/numbering-ranges/payrolls/9/current", handler.Requests[0].RequestUri!.AbsolutePath);
        Assert.Contains("\"current\":5", handler.RequestBodies[0]);
    }

    [Fact]
    public async Task DeleteInvoiceRangeAsync_NonJsonErrorBody_ThrowsWithBodyInsteadOfJsonException()
    {
        var handler = FakeHttpMessageHandler.Returning(HttpStatusCode.InternalServerError, "<html>oops</html>");
        var client = BuildClient(handler);

        var ex = await Assert.ThrowsAsync<FactusApiException>(() => client.DeleteInvoiceRangeAsync("1"));

        Assert.Contains("oops", ex.Message);
    }
}
