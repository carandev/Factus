using Factus.SDK.Exceptions;
using System.Net;
using Factus.SDK.Clients;
using Factus.SDK.Models.DebitNotes;
using Factus.SDK.Models.Invoices;
using Factus.SDK.Tests.TestHelpers;

namespace Factus.SDK.Tests;

public class FactusDebitNoteClientTests
{
    private static FactusDebitNoteClient BuildClient(FakeHttpMessageHandler handler)
    {
        var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://example.test") };
        return new FactusDebitNoteClient(httpClient);
    }

    [Fact]
    public async Task CreateDebitNoteAsync_PostsToDebitNotesValidate()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"ok\",\"data\":{}}");
        var client = BuildClient(handler);
        var request = new CreateDebitNoteRequest
        {
            ReferenceCode = "DEBITO-1",
            CorrectionConceptCode = "4",
            BillNumber = "FE-1"
        };

        await client.CreateDebitNoteAsync(request);

        Assert.Single(handler.Requests);
        Assert.Equal(HttpMethod.Post, handler.Requests[0].Method);
        Assert.Equal("/v2/debit-notes/validate", handler.Requests[0].RequestUri!.AbsolutePath);
        Assert.Contains("\"bill_number\":\"FE-1\"", handler.RequestBodies[0]);
        Assert.Contains("\"correction_concept_code\":\"4\"", handler.RequestBodies[0]);
    }

    [Fact]
    public async Task CreateDebitNoteAsync_DisposesHttpResponseMessage()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"ok\",\"data\":{}}");
        var client = BuildClient(handler);

        await client.CreateDebitNoteAsync(new CreateDebitNoteRequest());

        Assert.Single(handler.Responses);
        Assert.True(handler.Responses[0].WasDisposed);
    }

    [Fact]
    public async Task CreateDebitNoteAsync_DefaultsCustomizationIdTo30()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"ok\",\"data\":{}}");
        var client = BuildClient(handler);

        await client.CreateDebitNoteAsync(new CreateDebitNoteRequest());

        Assert.Contains("\"customization_id\":\"30\"", handler.RequestBodies[0]);
    }

    [Fact]
    public async Task GetDebitNoteAsync_GetsFromDebitNotesByNumber()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"ok\",\"data\":{\"number\":\"ND-1\"}}");
        var client = BuildClient(handler);

        var response = await client.GetDebitNoteAsync("ND-1");

        Assert.Equal("/v2/debit-notes/ND-1", handler.Requests[0].RequestUri!.AbsolutePath);
        Assert.Equal("ND-1", response!.Data.Number);
    }

    [Fact]
    public async Task GetDebitNotesAsync_BuildsQueryStringFromFilter()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"ok\",\"data\":{\"data\":[],\"pagination\":{}}}");
        var client = BuildClient(handler);
        var filter = new FactusDebitNoteListFilter { ReferenceCode = "DEBITO-1", Status = 1 };

        await client.GetDebitNotesAsync(filter, page: 2);

        var uri = handler.Requests[0].RequestUri!;
        Assert.Equal("/v2/debit-notes", uri.AbsolutePath);
        Assert.Contains("page=2", uri.Query);
        Assert.Contains("filter[reference_code]=DEBITO-1", uri.Query);
        Assert.Contains("filter[status]=1", uri.Query);
    }

    [Fact]
    public async Task DeleteDebitNoteAsync_DeletesFromDebitNotesDestroyRoute()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"ok\"}");
        var client = BuildClient(handler);

        await client.DeleteDebitNoteAsync("REF-1");

        Assert.Equal(HttpMethod.Delete, handler.Requests[0].Method);
        Assert.Equal("/v2/debit-notes/reference/REF-1", handler.Requests[0].RequestUri!.AbsolutePath);
    }

    [Fact]
    public async Task DeleteDebitNoteAsync_NonJsonErrorBody_ThrowsWithBodyInsteadOfJsonException()
    {
        var handler = FakeHttpMessageHandler.Returning(HttpStatusCode.InternalServerError, "<html>oops</html>");
        var client = BuildClient(handler);

        var ex = await Assert.ThrowsAsync<FactusApiException>(() => client.DeleteDebitNoteAsync("REF-1"));

        Assert.Contains("oops", ex.Message);
    }

    [Fact]
    public async Task DownloadPdfAsync_GetsFromDownloadPdfRoute()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"ok\",\"data\":{\"file_name\":\"f\",\"pdf_base_64_encoded\":\"AA==\"}}");
        var client = BuildClient(handler);

        await client.DownloadPdfAsync("ND-1");

        Assert.Equal("/v2/debit-notes/ND-1/download-pdf", handler.Requests[0].RequestUri!.AbsolutePath);
        Assert.True(handler.Responses[0].WasDisposed);
    }

    [Fact]
    public async Task DownloadPdfAsync_NonJsonErrorBody_ThrowsWithBodyInsteadOfJsonException()
    {
        var handler = FakeHttpMessageHandler.Returning(HttpStatusCode.InternalServerError, "<html>Internal Server Error</html>");
        var client = BuildClient(handler);

        var ex = await Assert.ThrowsAsync<FactusApiException>(() => client.DownloadPdfAsync("ND-1"));

        Assert.Contains("Internal Server Error", ex.Message);
    }

    [Fact]
    public async Task DownloadXmlAsync_GetsFromDownloadXmlRoute()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"ok\",\"data\":{\"file_name\":\"f\",\"xml_base_64_encoded\":\"AA==\"}}");
        var client = BuildClient(handler);

        await client.DownloadXmlAsync("ND-1");

        Assert.Equal("/v2/debit-notes/ND-1/download-xml", handler.Requests[0].RequestUri!.AbsolutePath);
    }

    [Fact]
    public async Task DownloadAttachedDocumentXmlAsync_GetsFromDownloadAttachedDocumentXmlRoute()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"ok\",\"data\":{\"file_name\":\"f\",\"xml_base_64_encoded\":\"AA==\"}}");
        var client = BuildClient(handler);

        await client.DownloadAttachedDocumentXmlAsync("ND-1");

        Assert.Equal("/v2/debit-notes/ND-1/download-attached-document-xml", handler.Requests[0].RequestUri!.AbsolutePath);
    }

    [Fact]
    public async Task GetEmailContentAsync_GetsFromEmailContentRoute()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"ok\",\"data\":{\"subject\":\"s\",\"body\":\"b\"}}");
        var client = BuildClient(handler);

        var response = await client.GetEmailContentAsync("ND-1");

        Assert.Equal("/v2/debit-notes/ND-1/email-content", handler.Requests[0].RequestUri!.AbsolutePath);
        Assert.Equal("s", response!.Data!.Subject);
    }

    [Fact]
    public async Task SendEmailAsync_PostsToSendEmailRoute()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"ok\"}");
        var client = BuildClient(handler);
        var request = new FactusSendEmailRequest { Email = "a@b.com" };

        await client.SendEmailAsync("ND-1", request);

        Assert.Equal("/v2/debit-notes/ND-1/send-email", handler.Requests[0].RequestUri!.AbsolutePath);
        Assert.Contains("\"email\":\"a@b.com\"", handler.RequestBodies[0]);
    }
}
