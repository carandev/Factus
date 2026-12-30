using Factus.SDK.Exceptions;
using System.Net;
using Factus.SDK.Clients;
using Factus.SDK.Models.Payrolls;
using Factus.SDK.Tests.TestHelpers;
using Factus.SDK.Validation;

namespace Factus.SDK.Tests;

public class FactusPayrollClientTests
{
    private static FactusPayrollClient BuildClient(FakeHttpMessageHandler handler)
    {
        var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://example.test") };
        return new FactusPayrollClient(httpClient);
    }

    [Fact]
    public async Task CreatePayrollAsync_PostsToPayrollsRouteWithoutValidateSuffix()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"ok\",\"data\":{\"reference_code\":\"NOM-1\"}}");
        var client = BuildClient(handler);
        var request = new CreatePayrollRequest
        {
            ReferenceCode = "NOM-1",
            NumberingRangeId = "01HXYZ",
        };

        var response = await client.CreatePayrollAsync(request);

        Assert.Single(handler.Requests);
        Assert.Equal(HttpMethod.Post, handler.Requests[0].Method);
        Assert.Equal("/v2/payrolls", handler.Requests[0].RequestUri!.AbsolutePath);
        Assert.Contains("\"reference_code\":\"NOM-1\"", handler.RequestBodies[0]);
        Assert.Equal("NOM-1", response!.Data.ReferenceCode);
    }

    [Fact]
    public async Task CreatePayrollAsync_DisposesHttpResponseMessage()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"ok\",\"data\":{}}");
        var client = BuildClient(handler);

        await client.CreatePayrollAsync(new CreatePayrollRequest());

        Assert.Single(handler.Responses);
        Assert.True(handler.Responses[0].WasDisposed);
    }

    [Fact]
    public async Task GetPayrollAsync_GetsFromPayrollsByNumber()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"ok\",\"data\":{\"number\":\"NM1-1\"}}");
        var client = BuildClient(handler);

        var response = await client.GetPayrollAsync("NM1-1");

        Assert.Equal(HttpMethod.Get, handler.Requests[0].Method);
        Assert.Equal("/v2/payrolls/NM1-1", handler.Requests[0].RequestUri!.AbsolutePath);
        Assert.Equal("NM1-1", response!.Data.Number);
    }

    [Fact]
    public async Task GetPayrollsAsync_BuildsQueryStringFromFilterAndPage()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"ok\",\"data\":{\"data\":[],\"pagination\":{}}}");
        var client = BuildClient(handler);
        var filter = new FactusPayrollListFilter
        {
            IdentificationNumber = "123456789",
            Number = "NM1-1",
            Names = "Juan Perez",
        };

        await client.GetPayrollsAsync(filter, page: 2);

        var uri = handler.Requests[0].RequestUri!;
        Assert.Equal("/v2/payrolls", uri.AbsolutePath);
        Assert.Contains("page=2", uri.Query);
        Assert.Contains("filter[identification_number]=123456789", uri.Query);
        Assert.Contains("filter[number]=NM1-1", uri.Query);
        Assert.Contains("filter[names]=Juan%20Perez", uri.Query);
    }

    [Fact]
    public async Task DeletePayrollAsync_DeletesFromPayrollsReferenceRoute()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"ok\"}");
        var client = BuildClient(handler);

        await client.DeletePayrollAsync("REF-1");

        Assert.Equal(HttpMethod.Delete, handler.Requests[0].Method);
        Assert.Equal("/v2/payrolls/reference/REF-1", handler.Requests[0].RequestUri!.AbsolutePath);
    }

    [Fact]
    public async Task DeletePayrollAsync_NonJsonErrorBody_ThrowsWithBodyInsteadOfJsonException()
    {
        var handler = FakeHttpMessageHandler.Returning(HttpStatusCode.InternalServerError, "<html>oops</html>");
        var client = BuildClient(handler);

        var ex = await Assert.ThrowsAsync<FactusApiException>(() => client.DeletePayrollAsync("REF-1"));

        Assert.Contains("oops", ex.Message);
    }

    [Fact]
    public async Task DownloadPdfAsync_GetsFromDownloadPdfRoute()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"ok\",\"data\":{\"file_name\":\"f\",\"pdf_base_64_encoded\":\"AA==\"}}");
        var client = BuildClient(handler);

        await client.DownloadPdfAsync("NM1-1");

        Assert.Equal("/v2/payrolls/NM1-1/download-pdf", handler.Requests[0].RequestUri!.AbsolutePath);
        Assert.True(handler.Responses[0].WasDisposed);
    }

    [Fact]
    public async Task DownloadPdfAsync_NonJsonErrorBody_ThrowsWithBodyInsteadOfJsonException()
    {
        var handler = FakeHttpMessageHandler.Returning(HttpStatusCode.InternalServerError, "<html>Internal Server Error</html>");
        var client = BuildClient(handler);

        var ex = await Assert.ThrowsAsync<FactusApiException>(() => client.DownloadPdfAsync("NM1-1"));

        Assert.Contains("Internal Server Error", ex.Message);
    }

    [Fact]
    public async Task DownloadXmlAsync_GetsFromDownloadXmlRoute()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"ok\",\"data\":{\"file_name\":\"f\",\"xml_base_64_encoded\":\"AA==\"}}");
        var client = BuildClient(handler);

        await client.DownloadXmlAsync("NM1-1");

        Assert.Equal("/v2/payrolls/NM1-1/download-xml", handler.Requests[0].RequestUri!.AbsolutePath);
    }

    [Fact]
    public async Task CreatePayrollAsync_RequestFailsValidate_SendsRequestUnchangedWithoutCallingValidate()
    {
        var request = new CreatePayrollRequest();
        // Sanity check: this request is genuinely invalid per the opt-in validator's own rules
        // (ReferenceCode/NumberingRangeId/SettlementPeriod/Worker/Payment/Accruals are all missing).
        Assert.False(CreatePayrollRequestValidator.Validate(request).IsValid);

        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"ok\",\"data\":{}}");
        var client = BuildClient(handler);

        await client.CreatePayrollAsync(request);

        Assert.Equal(1, handler.CallCount);
        Assert.Single(handler.RequestBodies);
    }
}
