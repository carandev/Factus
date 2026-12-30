using Factus.SDK.Contracts;
using Factus.SDK.Helpers;
using Factus.SDK.Models.Invoices;
using Factus.SDK.Models.NumberingRanges;
using Factus.SDK.Utils;

namespace Factus.SDK.Clients;

public sealed class FactusNumberingRangeClient : IFactusNumberingRangeClient
{
    private readonly HttpClient _httpClient;

    public FactusNumberingRangeClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<FactusNumberingRangeResponse?> CreateInvoiceRangeAsync(
        CreateNumberingRangeRequest request,
        CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.PostAsFactusJsonAsync(
            FactusRoutes.NumberingRanges,
            request,
            cancellationToken);

        var content = await response.Content.ReadAsStringAsync(cancellationToken);

        return FactusResponseParser.ParseOrThrow<FactusNumberingRangeResponse>(response, content);
    }

    public Task<FactusInvoiceDeleteResponse?> DeleteInvoiceRangeAsync(
        string rangeId,
        CancellationToken cancellationToken = default)
    {
        return _httpClient.DeleteFromFactusJsonAsync<FactusInvoiceDeleteResponse>(
            $"{FactusRoutes.NumberingRanges}/{Uri.EscapeDataString(rangeId)}",
            cancellationToken);
    }

    public Task<FactusNumberingRangeResponse?> GetInvoiceRangeAsync(
        string rangeId,
        CancellationToken cancellationToken = default)
    {
        return _httpClient.GetFromFactusJsonAsync<FactusNumberingRangeResponse>(
            $"{FactusRoutes.NumberingRanges}/{Uri.EscapeDataString(rangeId)}",
            cancellationToken);
    }

    public Task<FactusNumberingRangeListResponse?> GetInvoiceRangesAsync(
        FactusNumberingRangeListFilter? filter = null,
        int page = 1,
        CancellationToken cancellationToken = default)
    {
        var filterQuery = filter?.ToQueryString();
        var url = string.IsNullOrEmpty(filterQuery)
            ? $"{FactusRoutes.NumberingRanges}?page={page}"
            : $"{FactusRoutes.NumberingRanges}?page={page}&{filterQuery}";

        return _httpClient.GetFromFactusJsonAsync<FactusNumberingRangeListResponse>(url, cancellationToken);
    }

    public Task<FactusSoftwareNumberingRangeListResponse?> GetSoftwareAssociatedRangesAsync(
        CancellationToken cancellationToken = default)
    {
        return _httpClient.GetFromFactusJsonAsync<FactusSoftwareNumberingRangeListResponse>(
            FactusRoutes.NumberingRangesAssociated,
            cancellationToken);
    }

    public Task<FactusNumberingRangeResponse?> ToggleInvoiceRangeStatusAsync(
        string rangeId,
        CancellationToken cancellationToken = default)
    {
        return _httpClient.PatchAsFactusJsonAsync<FactusNumberingRangeResponse>(
            $"{FactusRoutes.NumberingRanges}/{Uri.EscapeDataString(rangeId)}/toggle-status",
            cancellationToken);
    }

    public Task<FactusNumberingRangeResponse?> UpdateInvoiceRangeConsecutiveAsync(
        string rangeId,
        UpdateNumberingRangeConsecutiveRequest request,
        CancellationToken cancellationToken = default)
    {
        return _httpClient.PatchAsFactusJsonAsync<FactusNumberingRangeResponse, UpdateNumberingRangeConsecutiveRequest>(
            $"{FactusRoutes.NumberingRanges}/{Uri.EscapeDataString(rangeId)}/current",
            request,
            cancellationToken);
    }

    public async Task<FactusPayrollNumberingRangeResponse?> CreatePayrollRangeAsync(
        CreatePayrollNumberingRangeRequest request,
        CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.PostAsFactusJsonAsync(
            FactusRoutes.PayrollNumberingRanges,
            request,
            cancellationToken);

        var content = await response.Content.ReadAsStringAsync(cancellationToken);

        return FactusResponseParser.ParseOrThrow<FactusPayrollNumberingRangeResponse>(response, content);
    }

    public Task<FactusInvoiceDeleteResponse?> DeletePayrollRangeAsync(
        string rangeId,
        CancellationToken cancellationToken = default)
    {
        return _httpClient.DeleteFromFactusJsonAsync<FactusInvoiceDeleteResponse>(
            $"{FactusRoutes.PayrollNumberingRanges}/{Uri.EscapeDataString(rangeId)}",
            cancellationToken);
    }

    public Task<FactusPayrollNumberingRangeResponse?> GetPayrollRangeAsync(
        string rangeId,
        CancellationToken cancellationToken = default)
    {
        return _httpClient.GetFromFactusJsonAsync<FactusPayrollNumberingRangeResponse>(
            $"{FactusRoutes.PayrollNumberingRanges}/{Uri.EscapeDataString(rangeId)}",
            cancellationToken);
    }

    public Task<FactusPayrollNumberingRangeListResponse?> GetPayrollRangesAsync(
        FactusPayrollNumberingRangeListFilter? filter = null,
        int page = 1,
        CancellationToken cancellationToken = default)
    {
        var queryParams = new List<string> { $"page={page}" };

        var filterQuery = filter?.ToQueryString();
        if (!string.IsNullOrEmpty(filterQuery))
            queryParams.Add(filterQuery);

        var queryString = string.Join("&", queryParams);
        return _httpClient.GetFromFactusJsonAsync<FactusPayrollNumberingRangeListResponse>(
            $"{FactusRoutes.PayrollNumberingRanges}?{queryString}",
            cancellationToken);
    }

    public Task<FactusPayrollNumberingRangeResponse?> TogglePayrollRangeStatusAsync(
        string rangeId,
        CancellationToken cancellationToken = default)
    {
        return _httpClient.PatchAsFactusJsonAsync<FactusPayrollNumberingRangeResponse>(
            $"{FactusRoutes.PayrollNumberingRanges}/{Uri.EscapeDataString(rangeId)}/toggle-status",
            cancellationToken);
    }

    public Task<FactusPayrollNumberingRangeResponse?> UpdatePayrollRangeConsecutiveAsync(
        string rangeId,
        UpdateNumberingRangeConsecutiveRequest request,
        CancellationToken cancellationToken = default)
    {
        return _httpClient.PatchAsFactusJsonAsync<FactusPayrollNumberingRangeResponse, UpdateNumberingRangeConsecutiveRequest>(
            $"{FactusRoutes.PayrollNumberingRanges}/{Uri.EscapeDataString(rangeId)}/current",
            request,
            cancellationToken);
    }

    public async Task<FactusInvoiceDeleteResponse?> RestoreInvoiceRangeAsync(
        string rangeId,
        CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.PutAsync(
            $"{FactusRoutes.NumberingRanges}/{Uri.EscapeDataString(rangeId)}/restore",
            content: null,
            cancellationToken);
        var content = await response.Content.ReadAsStringAsync(cancellationToken);

        return FactusResponseParser.ParseOrThrow<FactusInvoiceDeleteResponse>(response, content);
    }
}
