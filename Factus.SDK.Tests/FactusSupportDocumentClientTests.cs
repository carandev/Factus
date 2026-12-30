using Factus.SDK.Exceptions;
using System.Net;
using Factus.SDK.Clients;
using Factus.SDK.Models.SupportDocuments;
using Factus.SDK.Tests.TestHelpers;

namespace Factus.SDK.Tests;

public class FactusSupportDocumentClientTests
{
    private static FactusSupportDocumentClient BuildClient(FakeHttpMessageHandler handler)
    {
        var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://example.test") };
        return new FactusSupportDocumentClient(httpClient);
    }

    [Fact]
    public async Task CreateSupportDocumentAsync_PostsToSupportDocumentsValidate()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"ok\",\"data\":{}}");
        var client = BuildClient(handler);
        var request = new CreateSupportDocumentRequest
        {
            ReferenceCode = "DS-1",
            Provider = new CreateSupportDocumentProvider { Identification = "2343543", Names = "Pepito Perez" }
        };

        await client.CreateSupportDocumentAsync(request);

        Assert.Single(handler.Requests);
        Assert.Equal(HttpMethod.Post, handler.Requests[0].Method);
        Assert.Equal("/v2/support-documents/validate", handler.Requests[0].RequestUri!.AbsolutePath);
        Assert.Contains("\"reference_code\":\"DS-1\"", handler.RequestBodies[0]);
        Assert.Contains("\"identification\":\"2343543\"", handler.RequestBodies[0]);
    }

    [Fact]
    public async Task CreateSupportDocumentAsync_DisposesHttpResponseMessage()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"ok\",\"data\":{}}");
        var client = BuildClient(handler);

        await client.CreateSupportDocumentAsync(new CreateSupportDocumentRequest());

        Assert.Single(handler.Responses);
        Assert.True(handler.Responses[0].WasDisposed);
    }

    [Fact]
    public async Task GetSupportDocumentAsync_GetsFromSupportDocumentsByNumber()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"ok\",\"data\":{\"number\":\"DS-1\"}}");
        var client = BuildClient(handler);

        var response = await client.GetSupportDocumentAsync("DS-1");

        Assert.Equal("/v2/support-documents/DS-1", handler.Requests[0].RequestUri!.AbsolutePath);
        Assert.Equal("DS-1", response!.Data.Number);
    }

    [Fact]
    public async Task GetSupportDocumentsAsync_BuildsQueryStringFromFilter()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"ok\",\"data\":{\"data\":[],\"pagination\":{}}}");
        var client = BuildClient(handler);
        var filter = new FactusSupportDocumentListFilter
        {
            ReferenceCode = "DS-1",
            Status = 1,
            PerPage = 20,
            CreatedAtStartDate = "2026-01-01",
            CreatedAtEndDate = "2026-01-31",
        };

        await client.GetSupportDocumentsAsync(filter, page: 2);

        var uri = handler.Requests[0].RequestUri!;
        Assert.Equal("/v2/support-documents", uri.AbsolutePath);
        Assert.Contains("page=2", uri.Query);
        Assert.Contains("filter[reference_code]=DS-1", uri.Query);
        Assert.Contains("filter[status]=1", uri.Query);
        Assert.Contains("filter[per_page]=20", uri.Query);
        Assert.Contains("filter[created_at][start_date]=2026-01-01", uri.Query);
        Assert.Contains("filter[created_at][end_date]=2026-01-31", uri.Query);
    }

    [Fact]
    public async Task DeleteSupportDocumentAsync_DeletesFromSupportDocumentsReferenceRoute()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"ok\"}");
        var client = BuildClient(handler);

        await client.DeleteSupportDocumentAsync("REF-1");

        Assert.Equal(HttpMethod.Delete, handler.Requests[0].Method);
        Assert.Equal("/v2/support-documents/reference/REF-1", handler.Requests[0].RequestUri!.AbsolutePath);
    }

    [Fact]
    public async Task DeleteSupportDocumentAsync_NonJsonErrorBody_ThrowsWithBodyInsteadOfJsonException()
    {
        var handler = FakeHttpMessageHandler.Returning(HttpStatusCode.InternalServerError, "<html>oops</html>");
        var client = BuildClient(handler);

        var ex = await Assert.ThrowsAsync<FactusApiException>(() => client.DeleteSupportDocumentAsync("REF-1"));

        Assert.Contains("oops", ex.Message);
    }

    [Fact]
    public async Task DownloadPdfAsync_GetsFromDownloadPdfRoute()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"ok\",\"data\":{\"file_name\":\"f\",\"pdf_base_64_encoded\":\"AA==\"}}");
        var client = BuildClient(handler);

        await client.DownloadPdfAsync("DS-1");

        Assert.Equal("/v2/support-documents/DS-1/download-pdf", handler.Requests[0].RequestUri!.AbsolutePath);
        Assert.True(handler.Responses[0].WasDisposed);
    }

    [Fact]
    public async Task DownloadPdfAsync_NonJsonErrorBody_ThrowsWithBodyInsteadOfJsonException()
    {
        var handler = FakeHttpMessageHandler.Returning(HttpStatusCode.InternalServerError, "<html>Internal Server Error</html>");
        var client = BuildClient(handler);

        var ex = await Assert.ThrowsAsync<FactusApiException>(() => client.DownloadPdfAsync("DS-1"));

        Assert.Contains("Internal Server Error", ex.Message);
    }

    [Fact]
    public async Task DownloadXmlAsync_GetsFromDownloadXmlRoute()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"ok\",\"data\":{\"file_name\":\"f\",\"xml_base_64_encoded\":\"AA==\"}}");
        var client = BuildClient(handler);

        await client.DownloadXmlAsync("DS-1");

        Assert.Equal("/v2/support-documents/DS-1/download-xml", handler.Requests[0].RequestUri!.AbsolutePath);
    }
}
