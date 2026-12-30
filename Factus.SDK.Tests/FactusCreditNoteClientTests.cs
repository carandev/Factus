using Factus.SDK.Exceptions;
using System.Net;
using Factus.SDK.Clients;
using Factus.SDK.Models.CreditNotes;
using Factus.SDK.Models.Invoices;
using Factus.SDK.Tests.TestHelpers;

namespace Factus.SDK.Tests;

public class FactusCreditNoteClientTests
{
    private static FactusCreditNoteClient BuildClient(FakeHttpMessageHandler handler)
    {
        var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://example.test") };
        return new FactusCreditNoteClient(httpClient);
    }

    [Fact]
    public async Task CreateCreditNoteAsync_PostsToCreditNotesValidate()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"ok\",\"data\":{}}");
        var client = BuildClient(handler);
        var request = new CreateCreditNoteRequest
        {
            ReferenceCode = "NOTA-1",
            CorrectionConceptCode = "2",
            BillNumber = "FE-1"
        };

        await client.CreateCreditNoteAsync(request);

        Assert.Single(handler.Requests);
        Assert.Equal(HttpMethod.Post, handler.Requests[0].Method);
        Assert.Equal("/v2/credit-notes/validate", handler.Requests[0].RequestUri!.AbsolutePath);
        Assert.Contains("\"bill_number\":\"FE-1\"", handler.RequestBodies[0]);
        Assert.Contains("\"correction_concept_code\":\"2\"", handler.RequestBodies[0]);
    }

    [Fact]
    public async Task CreateCreditNoteAsync_DisposesHttpResponseMessage()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"ok\",\"data\":{}}");
        var client = BuildClient(handler);

        await client.CreateCreditNoteAsync(new CreateCreditNoteRequest());

        Assert.Single(handler.Responses);
        Assert.True(handler.Responses[0].WasDisposed);
    }

    [Fact]
    public async Task GetCreditNoteAsync_GetsFromCreditNotesByNumber()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"ok\",\"data\":{\"number\":\"NC-1\"}}");
        var client = BuildClient(handler);

        var response = await client.GetCreditNoteAsync("NC-1");

        Assert.Equal("/v2/credit-notes/NC-1", handler.Requests[0].RequestUri!.AbsolutePath);
        Assert.Equal("NC-1", response!.Data.Number);
    }

    [Fact]
    public async Task GetCreditNotesAsync_BuildsQueryStringFromFilter()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"ok\",\"data\":{\"data\":[],\"pagination\":{}}}");
        var client = BuildClient(handler);
        var filter = new FactusCreditNoteListFilter { ReferenceCode = "NOTA-1", Status = 1 };

        await client.GetCreditNotesAsync(filter, page: 2);

        var uri = handler.Requests[0].RequestUri!;
        Assert.Equal("/v2/credit-notes", uri.AbsolutePath);
        Assert.Contains("page=2", uri.Query);
        Assert.Contains("filter[reference_code]=NOTA-1", uri.Query);
        Assert.Contains("filter[status]=1", uri.Query);
    }

    [Fact]
    public async Task DeleteCreditNoteAsync_DeletesFromCreditNotesDestroyRoute()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"ok\"}");
        var client = BuildClient(handler);

        await client.DeleteCreditNoteAsync("REF-1");

        Assert.Equal(HttpMethod.Delete, handler.Requests[0].Method);
        Assert.Equal("/v2/credit-notes/reference/REF-1", handler.Requests[0].RequestUri!.AbsolutePath);
    }

    [Fact]
    public async Task DeleteCreditNoteAsync_NonJsonErrorBody_ThrowsWithBodyInsteadOfJsonException()
    {
        var handler = FakeHttpMessageHandler.Returning(HttpStatusCode.InternalServerError, "<html>oops</html>");
        var client = BuildClient(handler);

        var ex = await Assert.ThrowsAsync<FactusApiException>(() => client.DeleteCreditNoteAsync("REF-1"));

        Assert.Contains("oops", ex.Message);
    }

    [Fact]
    public async Task DownloadPdfAsync_GetsFromDownloadPdfRoute()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"ok\",\"data\":{\"file_name\":\"f\",\"pdf_base_64_encoded\":\"AA==\"}}");
        var client = BuildClient(handler);

        await client.DownloadPdfAsync("NC-1");

        Assert.Equal("/v2/credit-notes/NC-1/download-pdf", handler.Requests[0].RequestUri!.AbsolutePath);
        Assert.True(handler.Responses[0].WasDisposed);
    }

    [Fact]
    public async Task DownloadPdfAsync_NonJsonErrorBody_ThrowsWithBodyInsteadOfJsonException()
    {
        var handler = FakeHttpMessageHandler.Returning(HttpStatusCode.InternalServerError, "<html>Internal Server Error</html>");
        var client = BuildClient(handler);

        var ex = await Assert.ThrowsAsync<FactusApiException>(() => client.DownloadPdfAsync("NC-1"));

        Assert.Contains("Internal Server Error", ex.Message);
    }

    [Fact]
    public async Task DownloadXmlAsync_GetsFromDownloadXmlRoute()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"ok\",\"data\":{\"file_name\":\"f\",\"xml_base_64_encoded\":\"AA==\"}}");
        var client = BuildClient(handler);

        await client.DownloadXmlAsync("NC-1");

        Assert.Equal("/v2/credit-notes/NC-1/download-xml", handler.Requests[0].RequestUri!.AbsolutePath);
    }

    [Fact]
    public async Task DownloadAttachedDocumentXmlAsync_GetsFromDownloadAttachedDocumentXmlRoute()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"ok\",\"data\":{\"file_name\":\"f\",\"xml_base_64_encoded\":\"AA==\"}}");
        var client = BuildClient(handler);

        await client.DownloadAttachedDocumentXmlAsync("NC-1");

        Assert.Equal("/v2/credit-notes/NC-1/download-attached-document-xml", handler.Requests[0].RequestUri!.AbsolutePath);
    }

    [Fact]
    public async Task GetEmailContentAsync_GetsFromEmailContentRoute()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"ok\",\"data\":{\"subject\":\"s\",\"body\":\"b\"}}");
        var client = BuildClient(handler);

        var response = await client.GetEmailContentAsync("NC-1");

        Assert.Equal("/v2/credit-notes/NC-1/email-content", handler.Requests[0].RequestUri!.AbsolutePath);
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

        await client.SendEmailAsync("NC-1", request);

        Assert.Equal("/v2/credit-notes/NC-1/send-email", handler.Requests[0].RequestUri!.AbsolutePath);
        Assert.Contains("\"email\":\"a@b.com\"", handler.RequestBodies[0]);
    }
}
