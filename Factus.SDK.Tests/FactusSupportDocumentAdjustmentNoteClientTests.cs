using Factus.SDK.Exceptions;
using System.Net;
using Factus.SDK.Clients;
using Factus.SDK.Models.SupportDocumentAdjustmentNotes;
using Factus.SDK.Models.SupportDocuments;
using Factus.SDK.Tests.TestHelpers;

namespace Factus.SDK.Tests;

public class FactusSupportDocumentAdjustmentNoteClientTests
{
    private static FactusSupportDocumentAdjustmentNoteClient BuildClient(FakeHttpMessageHandler handler)
    {
        var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://example.test") };
        return new FactusSupportDocumentAdjustmentNoteClient(httpClient);
    }

    [Fact]
    public async Task CreateAdjustmentNoteAsync_PostsToAdjustmentNotesValidate()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"ok\",\"data\":{}}");
        var client = BuildClient(handler);
        var request = new CreateAdjustmentNoteRequest
        {
            ReferenceCode = "AN-1",
            SupportDocumentNumber = "SEDS984000129",
            CorrectionConceptCode = "2",
            Provider = new CreateSupportDocumentProvider { Identification = "2343543", Names = "Pepito Perez" }
        };

        await client.CreateAdjustmentNoteAsync(request);

        Assert.Single(handler.Requests);
        Assert.Equal(HttpMethod.Post, handler.Requests[0].Method);
        Assert.Equal("/v2/adjustment-notes/validate", handler.Requests[0].RequestUri!.AbsolutePath);
        Assert.Contains("\"reference_code\":\"AN-1\"", handler.RequestBodies[0]);
        Assert.Contains("\"support_document_number\":\"SEDS984000129\"", handler.RequestBodies[0]);
        Assert.Contains("\"correction_concept_code\":\"2\"", handler.RequestBodies[0]);
    }

    [Fact]
    public async Task CreateAdjustmentNoteAsync_DisposesHttpResponseMessage()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"ok\",\"data\":{}}");
        var client = BuildClient(handler);

        await client.CreateAdjustmentNoteAsync(new CreateAdjustmentNoteRequest());

        Assert.Single(handler.Responses);
        Assert.True(handler.Responses[0].WasDisposed);
    }

    [Fact]
    public async Task GetAdjustmentNoteAsync_GetsFromAdjustmentNotesByNumber_AndParsesSupportDocumentReference()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"ok\",\"data\":{\"number\":\"NA1\",\"correction_concept\":{\"code\":\"5\",\"name\":\"Otros\"},\"support_document\":{\"number\":\"SEDS984000004\",\"cuds\":\"abc\"}}}");
        var client = BuildClient(handler);

        var response = await client.GetAdjustmentNoteAsync("NA1");

        Assert.Equal("/v2/adjustment-notes/NA1", handler.Requests[0].RequestUri!.AbsolutePath);
        Assert.Equal("NA1", response!.Data.Number);
        Assert.Equal("5", response.Data.CorrectionConcept.Code);
        Assert.Equal("SEDS984000004", response.Data.SupportDocument.Number);
    }

    [Fact]
    public async Task GetAdjustmentNotesAsync_BuildsQueryStringFromFilter()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"ok\",\"data\":{\"data\":[],\"pagination\":{}}}");
        var client = BuildClient(handler);
        var filter = new FactusAdjustmentNoteListFilter
        {
            ReferenceCode = "AN-1",
            Status = 1,
            PerPage = 20,
            CreatedAtStartDate = "2026-01-01",
            CreatedAtEndDate = "2026-01-31",
        };

        await client.GetAdjustmentNotesAsync(filter, page: 2);

        var uri = handler.Requests[0].RequestUri!;
        Assert.Equal("/v2/adjustment-notes", uri.AbsolutePath);
        Assert.Contains("page=2", uri.Query);
        Assert.Contains("filter[reference_code]=AN-1", uri.Query);
        Assert.Contains("filter[status]=1", uri.Query);
        Assert.Contains("filter[per_page]=20", uri.Query);
        Assert.Contains("filter[created_at][start_date]=2026-01-01", uri.Query);
        Assert.Contains("filter[created_at][end_date]=2026-01-31", uri.Query);
    }

    [Fact]
    public async Task DeleteAdjustmentNoteAsync_DeletesFromV1ReferenceRoute()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"ok\"}");
        var client = BuildClient(handler);

        await client.DeleteAdjustmentNoteAsync("REF-1");

        Assert.Equal(HttpMethod.Delete, handler.Requests[0].Method);
        Assert.Equal("/v2/adjustment-notes/reference/REF-1", handler.Requests[0].RequestUri!.AbsolutePath);
    }

    [Fact]
    public async Task DeleteAdjustmentNoteAsync_NonJsonErrorBody_ThrowsWithBodyInsteadOfJsonException()
    {
        var handler = FakeHttpMessageHandler.Returning(HttpStatusCode.InternalServerError, "<html>oops</html>");
        var client = BuildClient(handler);

        var ex = await Assert.ThrowsAsync<FactusApiException>(() => client.DeleteAdjustmentNoteAsync("REF-1"));

        Assert.Contains("oops", ex.Message);
    }

    [Fact]
    public async Task DownloadPdfAsync_GetsFromDownloadPdfRoute()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"ok\",\"data\":{\"file_name\":\"f\",\"pdf_base_64_encoded\":\"AA==\"}}");
        var client = BuildClient(handler);

        await client.DownloadPdfAsync("NA1");

        Assert.Equal("/v2/adjustment-notes/NA1/download-pdf", handler.Requests[0].RequestUri!.AbsolutePath);
        Assert.True(handler.Responses[0].WasDisposed);
    }

    [Fact]
    public async Task DownloadXmlAsync_GetsFromDownloadXmlRoute()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"ok\",\"data\":{\"file_name\":\"f\",\"xml_base_64_encoded\":\"AA==\"}}");
        var client = BuildClient(handler);

        await client.DownloadXmlAsync("NA1");

        Assert.Equal("/v2/adjustment-notes/NA1/download-xml", handler.Requests[0].RequestUri!.AbsolutePath);
    }
}
