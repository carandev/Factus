using Factus.SDK.Contracts;
using Factus.SDK.Helpers;
using Factus.SDK.Models.Invoices;
using Factus.SDK.Models.SupportDocumentAdjustmentNotes;
using Factus.SDK.Utils;

namespace Factus.SDK.Clients;

public sealed class FactusSupportDocumentAdjustmentNoteClient : IFactusSupportDocumentAdjustmentNoteClient
{
    private readonly HttpClient _httpClient;

    public FactusSupportDocumentAdjustmentNoteClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<FactusAdjustmentNoteResponse?> CreateAdjustmentNoteAsync(
        CreateAdjustmentNoteRequest request,
        CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.PostAsFactusJsonAsync(
            $"{FactusRoutes.AdjustmentNotes}/validate",
            request,
            cancellationToken);

        var content = await response.Content.ReadAsStringAsync(cancellationToken);

        return FactusResponseParser.ParseOrThrow<FactusAdjustmentNoteResponse>(response, content);
    }

    public async Task<FactusAdjustmentNoteResponse?> GetAdjustmentNoteAsync(
        string number,
        CancellationToken cancellationToken = default)
    {
        return await _httpClient.GetFromFactusJsonAsync<FactusAdjustmentNoteResponse>(
            $"{FactusRoutes.AdjustmentNotes}/{Uri.EscapeDataString(number)}",
            cancellationToken);
    }

    public async Task<FactusAdjustmentNoteListResponse?> GetAdjustmentNotesAsync(
        FactusAdjustmentNoteListFilter? filter = null,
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
        return await _httpClient.GetFromFactusJsonAsync<FactusAdjustmentNoteListResponse>(
            $"{FactusRoutes.AdjustmentNotes}?{queryString}",
            cancellationToken);
    }

    public async Task<FactusInvoiceDeleteResponse?> DeleteAdjustmentNoteAsync(
        string referenceCode,
        CancellationToken cancellationToken = default)
    {
        return await _httpClient.DeleteFromFactusJsonAsync<FactusInvoiceDeleteResponse>(
            $"{FactusRoutes.AdjustmentNotesDestroy}/{Uri.EscapeDataString(referenceCode)}",
            cancellationToken);
    }

    public async Task<FactusInvoicePdfResponse?> DownloadPdfAsync(
        string number,
        CancellationToken cancellationToken = default)
    {
        var url = $"{FactusRoutes.AdjustmentNotes}/{Uri.EscapeDataString(number)}/download-pdf";
        using var response = await _httpClient.GetAsync(url, cancellationToken);

        var content = await response.Content.ReadAsStringAsync(cancellationToken);

        return FactusResponseParser.ParseOrThrow<FactusInvoicePdfResponse>(response, content);
    }

    public async Task<FactusInvoiceXmlResponse?> DownloadXmlAsync(
        string number,
        CancellationToken cancellationToken = default)
    {
        var url = $"{FactusRoutes.AdjustmentNotes}/{Uri.EscapeDataString(number)}/download-xml";
        using var response = await _httpClient.GetAsync(url, cancellationToken);

        var content = await response.Content.ReadAsStringAsync(cancellationToken);

        return FactusResponseParser.ParseOrThrow<FactusInvoiceXmlResponse>(response, content);
    }
}
