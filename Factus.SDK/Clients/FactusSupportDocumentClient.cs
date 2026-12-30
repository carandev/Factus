using Factus.SDK.Contracts;
using Factus.SDK.Helpers;
using Factus.SDK.Models.Invoices;
using Factus.SDK.Models.SupportDocuments;
using Factus.SDK.Utils;

namespace Factus.SDK.Clients;

public sealed class FactusSupportDocumentClient : IFactusSupportDocumentClient
{
    private readonly HttpClient _httpClient;

    public FactusSupportDocumentClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<FactusSupportDocumentResponse?> CreateSupportDocumentAsync(
        CreateSupportDocumentRequest request,
        CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.PostAsFactusJsonAsync(
            $"{FactusRoutes.SupportDocuments}/validate",
            request,
            cancellationToken);

        var content = await response.Content.ReadAsStringAsync(cancellationToken);

        return FactusResponseParser.ParseOrThrow<FactusSupportDocumentResponse>(response, content);
    }

    public async Task<FactusSupportDocumentResponse?> GetSupportDocumentAsync(
        string number,
        CancellationToken cancellationToken = default)
    {
        return await _httpClient.GetFromFactusJsonAsync<FactusSupportDocumentResponse>(
            $"{FactusRoutes.SupportDocuments}/{Uri.EscapeDataString(number)}",
            cancellationToken);
    }

    public async Task<FactusSupportDocumentListResponse?> GetSupportDocumentsAsync(
        FactusSupportDocumentListFilter? filter = null,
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
        return await _httpClient.GetFromFactusJsonAsync<FactusSupportDocumentListResponse>(
            $"{FactusRoutes.SupportDocuments}?{queryString}",
            cancellationToken);
    }

    public async Task<FactusInvoiceDeleteResponse?> DeleteSupportDocumentAsync(
        string referenceCode,
        CancellationToken cancellationToken = default)
    {
        return await _httpClient.DeleteFromFactusJsonAsync<FactusInvoiceDeleteResponse>(
            $"{FactusRoutes.SupportDocumentsDestroy}/{Uri.EscapeDataString(referenceCode)}",
            cancellationToken);
    }

    public async Task<FactusInvoicePdfResponse?> DownloadPdfAsync(
        string number,
        CancellationToken cancellationToken = default)
    {
        var url = $"{FactusRoutes.SupportDocuments}/{Uri.EscapeDataString(number)}/download-pdf";
        using var response = await _httpClient.GetAsync(url, cancellationToken);

        var content = await response.Content.ReadAsStringAsync(cancellationToken);

        return FactusResponseParser.ParseOrThrow<FactusInvoicePdfResponse>(response, content);
    }

    public async Task<FactusInvoiceXmlResponse?> DownloadXmlAsync(
        string number,
        CancellationToken cancellationToken = default)
    {
        var url = $"{FactusRoutes.SupportDocuments}/{Uri.EscapeDataString(number)}/download-xml";
        using var response = await _httpClient.GetAsync(url, cancellationToken);

        var content = await response.Content.ReadAsStringAsync(cancellationToken);

        return FactusResponseParser.ParseOrThrow<FactusInvoiceXmlResponse>(response, content);
    }
}
