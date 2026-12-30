using Factus.SDK.Contracts;
using Factus.SDK.Helpers;
using Factus.SDK.Models.CreditNotes;
using Factus.SDK.Models.Invoices;
using Factus.SDK.Utils;

namespace Factus.SDK.Clients;

public sealed class FactusCreditNoteClient : IFactusCreditNoteClient
{
    private readonly HttpClient _httpClient;

    public FactusCreditNoteClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<FactusCreditNoteResponse?> CreateCreditNoteAsync(
        CreateCreditNoteRequest request,
        CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.PostAsFactusJsonAsync(
            $"{FactusRoutes.CreditNotes}/validate",
            request,
            cancellationToken);

        var content = await response.Content.ReadAsStringAsync(cancellationToken);

        return FactusResponseParser.ParseOrThrow<FactusCreditNoteResponse>(response, content);
    }

    public async Task<FactusCreditNoteResponse?> GetCreditNoteAsync(
        string number,
        CancellationToken cancellationToken = default)
    {
        return await _httpClient.GetFromFactusJsonAsync<FactusCreditNoteResponse>(
            $"{FactusRoutes.CreditNotes}/{Uri.EscapeDataString(number)}",
            cancellationToken);
    }

    public async Task<FactusCreditNoteListResponse?> GetCreditNotesAsync(
        FactusCreditNoteListFilter? filter = null,
        int page = 1,
        CancellationToken cancellationToken = default)
    {
        var queryParams = new List<string> { $"page={page}" };

        if (filter != null)
        {
            var filterQuery = filter.ToQueryString();
            if (!string.IsNullOrEmpty(filterQuery))
                queryParams.Add(filterQuery);
        }

        var queryString = string.Join("&", queryParams);
        return await _httpClient.GetFromFactusJsonAsync<FactusCreditNoteListResponse>(
            $"{FactusRoutes.CreditNotes}?{queryString}",
            cancellationToken);
    }

    public async Task<FactusInvoiceDeleteResponse?> DeleteCreditNoteAsync(
        string referenceCode,
        CancellationToken cancellationToken = default)
    {
        return await _httpClient.DeleteFromFactusJsonAsync<FactusInvoiceDeleteResponse>(
            $"{FactusRoutes.CreditNotesDestroy}/{Uri.EscapeDataString(referenceCode)}",
            cancellationToken);
    }

    public async Task<FactusInvoicePdfResponse?> DownloadPdfAsync(
        string number,
        CancellationToken cancellationToken = default)
    {
        var url = $"{FactusRoutes.CreditNotes}/{Uri.EscapeDataString(number)}/download-pdf";
        using var response = await _httpClient.GetAsync(url, cancellationToken);

        var content = await response.Content.ReadAsStringAsync(cancellationToken);

        return FactusResponseParser.ParseOrThrow<FactusInvoicePdfResponse>(response, content);
    }

    public async Task<FactusInvoiceXmlResponse?> DownloadXmlAsync(
        string number,
        CancellationToken cancellationToken = default)
    {
        var url = $"{FactusRoutes.CreditNotes}/{Uri.EscapeDataString(number)}/download-xml";
        using var response = await _httpClient.GetAsync(url, cancellationToken);

        var content = await response.Content.ReadAsStringAsync(cancellationToken);

        return FactusResponseParser.ParseOrThrow<FactusInvoiceXmlResponse>(response, content);
    }

    public async Task<FactusInvoiceXmlResponse?> DownloadAttachedDocumentXmlAsync(
        string number,
        CancellationToken cancellationToken = default)
    {
        var url = $"{FactusRoutes.CreditNotes}/{Uri.EscapeDataString(number)}/download-attached-document-xml";
        using var response = await _httpClient.GetAsync(url, cancellationToken);

        var content = await response.Content.ReadAsStringAsync(cancellationToken);

        return FactusResponseParser.ParseOrThrow<FactusInvoiceXmlResponse>(response, content);
    }

    public Task<FactusEmailContentResponse?> GetEmailContentAsync(
        string number,
        CancellationToken cancellationToken = default)
    {
        return _httpClient.GetFromFactusJsonAsync<FactusEmailContentResponse>(
            $"{FactusRoutes.CreditNotes}/{Uri.EscapeDataString(number)}/email-content",
            cancellationToken);
    }

    public async Task<FactusSendEmailResponse?> SendEmailAsync(
        string number,
        FactusSendEmailRequest request,
        CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.PostAsFactusJsonAsync(
            $"{FactusRoutes.CreditNotes}/{Uri.EscapeDataString(number)}/send-email",
            request,
            cancellationToken);

        var content = await response.Content.ReadAsStringAsync(cancellationToken);

        return FactusResponseParser.ParseOrThrow<FactusSendEmailResponse>(response, content);
    }
}
