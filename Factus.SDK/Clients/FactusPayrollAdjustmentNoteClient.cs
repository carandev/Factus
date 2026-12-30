using Factus.SDK.Contracts;
using Factus.SDK.Helpers;
using Factus.SDK.Models.Invoices;
using Factus.SDK.Models.PayrollAdjustmentNotes;
using Factus.SDK.Utils;

namespace Factus.SDK.Clients;

/// <summary>
/// Cliente tipado para las notas de ajuste a nómina electrónica. Espeja las convenciones de
/// <see cref="FactusPayrollClient"/>.
/// </summary>
public sealed class FactusPayrollAdjustmentNoteClient : IFactusPayrollAdjustmentNoteClient
{
    private readonly HttpClient _httpClient;

    public FactusPayrollAdjustmentNoteClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<FactusPayrollAdjustmentNoteResponse?> CreateAsync(
        CreatePayrollAdjustmentNoteRequest request,
        CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.PostAsFactusJsonAsync(
            FactusRoutes.AdjustmentPayrolls,
            request,
            cancellationToken);

        var content = await response.Content.ReadAsStringAsync(cancellationToken);

        return FactusResponseParser.ParseOrThrow<FactusPayrollAdjustmentNoteResponse>(response, content);
    }

    public async Task<FactusPayrollAdjustmentNoteResponse?> GetAsync(
        string number,
        CancellationToken cancellationToken = default)
    {
        return await _httpClient.GetFromFactusJsonAsync<FactusPayrollAdjustmentNoteResponse>(
            $"{FactusRoutes.AdjustmentPayrolls}/{Uri.EscapeDataString(number)}",
            cancellationToken);
    }

    public async Task<FactusPayrollAdjustmentNoteListResponse?> GetListAsync(
        FactusPayrollAdjustmentNoteListFilter? filter = null,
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
        return await _httpClient.GetFromFactusJsonAsync<FactusPayrollAdjustmentNoteListResponse>(
            $"{FactusRoutes.AdjustmentPayrolls}?{queryString}",
            cancellationToken);
    }

    public async Task<FactusInvoiceDeleteResponse?> DeleteAsync(
        string referenceCode,
        CancellationToken cancellationToken = default)
    {
        return await _httpClient.DeleteFromFactusJsonAsync<FactusInvoiceDeleteResponse>(
            $"{FactusRoutes.AdjustmentPayrollsDestroy}/{Uri.EscapeDataString(referenceCode)}",
            cancellationToken);
    }

    public async Task<FactusInvoiceXmlResponse?> DownloadXmlAsync(
        string number,
        CancellationToken cancellationToken = default)
    {
        var url = $"{FactusRoutes.AdjustmentPayrolls}/{Uri.EscapeDataString(number)}/download-xml";
        using var response = await _httpClient.GetAsync(url, cancellationToken);

        var content = await response.Content.ReadAsStringAsync(cancellationToken);

        return FactusResponseParser.ParseOrThrow<FactusInvoiceXmlResponse>(response, content);
    }

    public async Task<FactusInvoicePdfResponse?> DownloadPdfAsync(
        string number,
        CancellationToken cancellationToken = default)
    {
        var url = $"{FactusRoutes.AdjustmentPayrolls}/{Uri.EscapeDataString(number)}/download-pdf";
        using var response = await _httpClient.GetAsync(url, cancellationToken);
        var content = await response.Content.ReadAsStringAsync(cancellationToken);

        return FactusResponseParser.ParseOrThrow<FactusInvoicePdfResponse>(response, content);
    }

    public async Task<FactusInvoiceXmlResponse?> DownloadApplicationResponseAsync(
        string number,
        CancellationToken cancellationToken = default)
    {
        var url = $"{FactusRoutes.AdjustmentPayrolls}/{Uri.EscapeDataString(number)}/download-application-response";
        using var response = await _httpClient.GetAsync(url, cancellationToken);
        var content = await response.Content.ReadAsStringAsync(cancellationToken);

        return FactusResponseParser.ParseOrThrow<FactusInvoiceXmlResponse>(response, content);
    }
}
