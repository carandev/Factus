using Factus.SDK.Exceptions;
using System.Net;
using Factus.SDK.Clients;
using Factus.SDK.Models.PayrollAdjustmentNotes;
using Factus.SDK.Tests.TestHelpers;

namespace Factus.SDK.Tests;

public class FactusPayrollAdjustmentNoteClientTests
{
    private static FactusPayrollAdjustmentNoteClient BuildClient(FakeHttpMessageHandler handler)
    {
        var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://example.test") };
        return new FactusPayrollAdjustmentNoteClient(httpClient);
    }

    [Fact]
    public async Task CreateAsync_PostsToAdjustmentPayrollsRoute()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"ok\",\"data\":{\"reference_code\":\"NAN-1\",\"payroll_number\":\"NEF110\"}}");
        var client = BuildClient(handler);
        var request = new CreatePayrollAdjustmentNoteRequest
        {
            ReferenceCode = "NAN-1",
            PayrollNumber = "NEF110",
            NumberingRangeId = "01kpdv25zj3f7sd5sedemgbnx9",
        };

        var response = await client.CreateAsync(request);

        Assert.Single(handler.Requests);
        Assert.Equal(HttpMethod.Post, handler.Requests[0].Method);
        Assert.Equal("/v2/adjustment-payrolls", handler.Requests[0].RequestUri!.AbsolutePath);
        Assert.Contains("\"payroll_number\":\"NEF110\"", handler.RequestBodies[0]);
        Assert.Equal("NAN-1", response!.Data.ReferenceCode);
        Assert.Equal("NEF110", response.Data.PayrollNumber);
    }

    [Fact]
    public async Task CreateAsync_DocumentedResponse_PopulatesReferencedPayroll()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            """
            {"status":"Created","message":"ok","data":{"number":"NA1","cune":"c1","qr":"q","errors":[],
             "company":{"nit":"900000000"},
             "payroll":{"number":"NEF110","cune":"c0","worker":{"name":"Juan Perez","municipality":{"code":"68679","name":"San Gil"}}}}}
            """);
        var client = BuildClient(handler);

        var response = await client.CreateAsync(new CreatePayrollAdjustmentNoteRequest());

        Assert.NotNull(response);
        Assert.Equal("c1", response.Data.Cune);
        Assert.Empty(response.Data.Errors!);
        Assert.Equal("900000000", response.Data.Company?.Nit);
        Assert.Equal("NEF110", response.Data.Payroll?.Number);
        Assert.Equal("Juan Perez", response.Data.Payroll?.Worker?.Name);
    }

    [Fact]
    public async Task CreateAsync_DisposesHttpResponseMessage()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"ok\",\"data\":{}}");
        var client = BuildClient(handler);

        await client.CreateAsync(new CreatePayrollAdjustmentNoteRequest());

        Assert.Single(handler.Responses);
        Assert.True(handler.Responses[0].WasDisposed);
    }

    [Fact]
    public async Task GetAsync_GetsFromAdjustmentPayrollsByNumber()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"ok\",\"data\":{\"number\":\"NAN-1\"}}");
        var client = BuildClient(handler);

        var response = await client.GetAsync("NAN-1");

        Assert.Equal(HttpMethod.Get, handler.Requests[0].Method);
        Assert.Equal("/v2/adjustment-payrolls/NAN-1", handler.Requests[0].RequestUri!.AbsolutePath);
        Assert.Equal("NAN-1", response!.Data.Number);
    }

    [Fact]
    public async Task GetListAsync_BuildsQueryStringFromFilterAndPage()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"ok\",\"data\":{\"data\":[],\"pagination\":{}}}");
        var client = BuildClient(handler);
        var filter = new FactusPayrollAdjustmentNoteListFilter
        {
            IdentificationNumber = "123456789",
            Number = "NAN-1",
            Names = "Juan Perez",
        };

        await client.GetListAsync(filter, page: 2);

        var uri = handler.Requests[0].RequestUri!;
        Assert.Equal("/v2/adjustment-payrolls", uri.AbsolutePath);
        Assert.Contains("page=2", uri.Query);
        Assert.Contains("filter[identification_number]=123456789", uri.Query);
        Assert.Contains("filter[number]=NAN-1", uri.Query);
        Assert.Contains("filter[names]=Juan%20Perez", uri.Query);
    }

    [Fact]
    public async Task DeleteAsync_DeletesFromAdjustmentPayrollsReferenceRoute_NoDestroySegment()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"ok\"}");
        var client = BuildClient(handler);

        await client.DeleteAsync("REF-1");

        Assert.Equal(HttpMethod.Delete, handler.Requests[0].Method);
        Assert.Equal("/v2/adjustment-payrolls/reference/REF-1", handler.Requests[0].RequestUri!.AbsolutePath);
    }

    [Fact]
    public async Task DeleteAsync_NonJsonErrorBody_ThrowsWithBodyInsteadOfJsonException()
    {
        var handler = FakeHttpMessageHandler.Returning(HttpStatusCode.InternalServerError, "<html>oops</html>");
        var client = BuildClient(handler);

        var ex = await Assert.ThrowsAsync<FactusApiException>(() => client.DeleteAsync("REF-1"));

        Assert.Contains("oops", ex.Message);
    }

    [Fact]
    public async Task DownloadXmlAsync_GetsFromDownloadXmlRoute()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"ok\",\"data\":{\"file_name\":\"f\",\"xml_base_64_encoded\":\"AA==\"}}");
        var client = BuildClient(handler);

        await client.DownloadXmlAsync("NAN-1");

        Assert.Equal("/v2/adjustment-payrolls/NAN-1/download-xml", handler.Requests[0].RequestUri!.AbsolutePath);
        Assert.True(handler.Responses[0].WasDisposed);
    }

    [Fact]
    public async Task DownloadXmlAsync_NonJsonErrorBody_ThrowsWithBodyInsteadOfJsonException()
    {
        var handler = FakeHttpMessageHandler.Returning(HttpStatusCode.InternalServerError, "<html>Internal Server Error</html>");
        var client = BuildClient(handler);

        var ex = await Assert.ThrowsAsync<FactusApiException>(() => client.DownloadXmlAsync("NAN-1"));

        Assert.Contains("Internal Server Error", ex.Message);
    }
}
