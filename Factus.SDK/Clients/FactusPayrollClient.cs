using Factus.SDK.Contracts;
using Factus.SDK.Helpers;
using Factus.SDK.Models.Invoices;
using Factus.SDK.Models.Payrolls;
using Factus.SDK.Utils;

namespace Factus.SDK.Clients;

/// <summary>
/// Cliente tipado para la nómina electrónica. Espeja las convenciones de
/// <see cref="FactusSupportDocumentClient"/>.
/// </summary>
public sealed class FactusPayrollClient : IFactusPayrollClient
{
    private readonly HttpClient _httpClient;

    public FactusPayrollClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<FactusPayrollResponse?> CreatePayrollAsync(
        CreatePayrollRequest request,
        CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.PostAsFactusJsonAsync(
            FactusRoutes.Payrolls,
            request,
            cancellationToken);

        var content = await response.Content.ReadAsStringAsync(cancellationToken);

        return FactusResponseParser.ParseOrThrow<FactusPayrollResponse>(response, content);
    }

    public async Task<FactusPayrollResponse?> GetPayrollAsync(
        string number,
        CancellationToken cancellationToken = default)
    {
        return await _httpClient.GetFromFactusJsonAsync<FactusPayrollResponse>(
            $"{FactusRoutes.Payrolls}/{Uri.EscapeDataString(number)}",
            cancellationToken);
    }

    public async Task<FactusPayrollListResponse?> GetPayrollsAsync(
        FactusPayrollListFilter? filter = null,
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
        return await _httpClient.GetFromFactusJsonAsync<FactusPayrollListResponse>(
            $"{FactusRoutes.Payrolls}?{queryString}",
            cancellationToken);
    }

    public async Task<FactusInvoiceDeleteResponse?> DeletePayrollAsync(
        string referenceCode,
        CancellationToken cancellationToken = default)
    {
        return await _httpClient.DeleteFromFactusJsonAsync<FactusInvoiceDeleteResponse>(
            $"{FactusRoutes.PayrollsDestroy}/{Uri.EscapeDataString(referenceCode)}",
            cancellationToken);
    }

    public async Task<FactusInvoicePdfResponse?> DownloadPdfAsync(
        string number,
        CancellationToken cancellationToken = default)
    {
        var url = $"{FactusRoutes.Payrolls}/{Uri.EscapeDataString(number)}/download-pdf";
        using var response = await _httpClient.GetAsync(url, cancellationToken);

        var content = await response.Content.ReadAsStringAsync(cancellationToken);

        return FactusResponseParser.ParseOrThrow<FactusInvoicePdfResponse>(response, content);
    }

    public async Task<FactusInvoiceXmlResponse?> DownloadXmlAsync(
        string number,
        CancellationToken cancellationToken = default)
    {
        var url = $"{FactusRoutes.Payrolls}/{Uri.EscapeDataString(number)}/download-xml";
        using var response = await _httpClient.GetAsync(url, cancellationToken);

        var content = await response.Content.ReadAsStringAsync(cancellationToken);

        return FactusResponseParser.ParseOrThrow<FactusInvoiceXmlResponse>(response, content);
    }

    public async Task<FactusInvoiceXmlResponse?> DownloadApplicationResponseAsync(
        string number,
        CancellationToken cancellationToken = default)
    {
        var url = $"{FactusRoutes.Payrolls}/{Uri.EscapeDataString(number)}/download-application-response";
        using var response = await _httpClient.GetAsync(url, cancellationToken);
        var content = await response.Content.ReadAsStringAsync(cancellationToken);

        return FactusResponseParser.ParseOrThrow<FactusInvoiceXmlResponse>(response, content);
    }
}
