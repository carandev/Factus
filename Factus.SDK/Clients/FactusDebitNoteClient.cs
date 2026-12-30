using Factus.SDK.Contracts;
using Factus.SDK.Helpers;
using Factus.SDK.Models.DebitNotes;
using Factus.SDK.Models.Invoices;
using Factus.SDK.Utils;

namespace Factus.SDK.Clients;

public sealed class FactusDebitNoteClient : IFactusDebitNoteClient
{
    private readonly HttpClient _httpClient;

    public FactusDebitNoteClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<FactusDebitNoteResponse?> CreateDebitNoteAsync(
        CreateDebitNoteRequest request,
        CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.PostAsFactusJsonAsync(
            $"{FactusRoutes.DebitNotes}/validate",
            request,
            cancellationToken);

        var content = await response.Content.ReadAsStringAsync(cancellationToken);

        return FactusResponseParser.ParseOrThrow<FactusDebitNoteResponse>(response, content);
    }

    public async Task<FactusDebitNoteResponse?> GetDebitNoteAsync(
        string number,
        CancellationToken cancellationToken = default)
    {
        return await _httpClient.GetFromFactusJsonAsync<FactusDebitNoteResponse>(
            $"{FactusRoutes.DebitNotes}/{Uri.EscapeDataString(number)}",
            cancellationToken);
    }

    public async Task<FactusDebitNoteListResponse?> GetDebitNotesAsync(
        FactusDebitNoteListFilter? filter = null,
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
        return await _httpClient.GetFromFactusJsonAsync<FactusDebitNoteListResponse>(
            $"{FactusRoutes.DebitNotes}?{queryString}",
            cancellationToken);
    }

    public async Task<FactusInvoiceDeleteResponse?> DeleteDebitNoteAsync(
        string referenceCode,
        CancellationToken cancellationToken = default)
    {
        return await _httpClient.DeleteFromFactusJsonAsync<FactusInvoiceDeleteResponse>(
            $"{FactusRoutes.DebitNotesDestroy}/{Uri.EscapeDataString(referenceCode)}",
            cancellationToken);
    }

    public async Task<FactusInvoicePdfResponse?> DownloadPdfAsync(
        string number,
        CancellationToken cancellationToken = default)
    {
        var url = $"{FactusRoutes.DebitNotes}/{Uri.EscapeDataString(number)}/download-pdf";
        using var response = await _httpClient.GetAsync(url, cancellationToken);

        var content = await response.Content.ReadAsStringAsync(cancellationToken);

        return FactusResponseParser.ParseOrThrow<FactusInvoicePdfResponse>(response, content);
    }

    public async Task<FactusInvoiceXmlResponse?> DownloadXmlAsync(
        string number,
        CancellationToken cancellationToken = default)
    {
        var url = $"{FactusRoutes.DebitNotes}/{Uri.EscapeDataString(number)}/download-xml";
        using var response = await _httpClient.GetAsync(url, cancellationToken);

        var content = await response.Content.ReadAsStringAsync(cancellationToken);

        return FactusResponseParser.ParseOrThrow<FactusInvoiceXmlResponse>(response, content);
    }

    public async Task<FactusInvoiceXmlResponse?> DownloadAttachedDocumentXmlAsync(
        string number,
        CancellationToken cancellationToken = default)
    {
        var url = $"{FactusRoutes.DebitNotes}/{Uri.EscapeDataString(number)}/download-attached-document-xml";
        using var response = await _httpClient.GetAsync(url, cancellationToken);

        var content = await response.Content.ReadAsStringAsync(cancellationToken);

        return FactusResponseParser.ParseOrThrow<FactusInvoiceXmlResponse>(response, content);
    }

    public Task<FactusEmailContentResponse?> GetEmailContentAsync(
        string number,
        CancellationToken cancellationToken = default)
    {
        return _httpClient.GetFromFactusJsonAsync<FactusEmailContentResponse>(
            $"{FactusRoutes.DebitNotes}/{Uri.EscapeDataString(number)}/email-content",
            cancellationToken);
    }

    public async Task<FactusSendEmailResponse?> SendEmailAsync(
        string number,
        FactusSendEmailRequest request,
        CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.PostAsFactusJsonAsync(
            $"{FactusRoutes.DebitNotes}/{Uri.EscapeDataString(number)}/send-email",
            request,
            cancellationToken);

        var content = await response.Content.ReadAsStringAsync(cancellationToken);

        return FactusResponseParser.ParseOrThrow<FactusSendEmailResponse>(response, content);
    }
}
