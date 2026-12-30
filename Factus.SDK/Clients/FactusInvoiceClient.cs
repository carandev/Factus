using Factus.SDK.Contracts;
using Factus.SDK.Helpers;
using Factus.SDK.Models.Invoices;
using Factus.SDK.Utils;

namespace Factus.SDK.Clients;

public sealed class FactusInvoiceClient : IFactusInvoiceClient
{
    private readonly HttpClient _httpClient;

    public FactusInvoiceClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<FactusInvoiceResponse?> CreateInvoiceAsync(
        CreateInvoiceRequest request,
        CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.PostAsFactusJsonAsync(
            $"{FactusRoutes.Bills}/validate",
            request,
            cancellationToken);

        var content = await response.Content.ReadAsStringAsync(cancellationToken);

        return FactusResponseParser.ParseOrThrow<FactusInvoiceResponse>(response, content);
    }

    public async Task<FactusInvoiceResponse?> GetInvoiceAsync(
        string number,
        CancellationToken cancellationToken = default)
    {
        return await _httpClient.GetFromFactusJsonAsync<FactusInvoiceResponse>(
            $"{FactusRoutes.Bills}/{Uri.EscapeDataString(number)}",
            cancellationToken);
    }

    public async Task<FactusInvoiceListResponse?> GetInvoicesAsync(
        FactusInvoiceListFilter? filter = null,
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
        return await _httpClient.GetFromFactusJsonAsync<FactusInvoiceListResponse>(
            $"{FactusRoutes.Bills}?{queryString}",
            cancellationToken);
    }

    public async Task<FactusInvoiceDeleteResponse?> DeleteInvoiceAsync(
        string referenceCode,
        CancellationToken cancellationToken = default)
    {
        return await _httpClient.DeleteFromFactusJsonAsync<FactusInvoiceDeleteResponse>(
            $"{FactusRoutes.BillsDestroy}/{Uri.EscapeDataString(referenceCode)}",
            cancellationToken);
    }

    public async Task<FactusInvoicePdfResponse?> DownloadPdfAsync(
        string number,
        CancellationToken cancellationToken = default)
    {
        var url = $"{FactusRoutes.Bills}/{Uri.EscapeDataString(number)}/download-pdf";
        using var response = await _httpClient.GetAsync(url, cancellationToken);

        var content = await response.Content.ReadAsStringAsync(cancellationToken);

        return FactusResponseParser.ParseOrThrow<FactusInvoicePdfResponse>(response, content);
    }

    public async Task<FactusInvoiceXmlResponse?> DownloadXmlAsync(
        string number,
        CancellationToken cancellationToken = default)
    {
        var url = $"{FactusRoutes.Bills}/{Uri.EscapeDataString(number)}/download-xml";
        using var response = await _httpClient.GetAsync(url, cancellationToken);

        var content = await response.Content.ReadAsStringAsync(cancellationToken);

        return FactusResponseParser.ParseOrThrow<FactusInvoiceXmlResponse>(response, content);
    }

    public async Task<FactusSendEmailResponse?> SendEmailAsync(
        string number,
        FactusSendEmailRequest request,
        CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.PostAsFactusJsonAsync(
            $"{FactusRoutes.Bills}/{Uri.EscapeDataString(number)}/send-email",
            request,
            cancellationToken);

        var content = await response.Content.ReadAsStringAsync(cancellationToken);

        return FactusResponseParser.ParseOrThrow<FactusSendEmailResponse>(response, content);
    }

    public async Task<FactusInvoiceXmlResponse?> DownloadAttachedDocumentXmlAsync(
        string number,
        CancellationToken cancellationToken = default)
    {
        var url = $"{FactusRoutes.Bills}/{Uri.EscapeDataString(number)}/download-attached-document-xml";
        using var response = await _httpClient.GetAsync(url, cancellationToken);
        var content = await response.Content.ReadAsStringAsync(cancellationToken);
        return FactusResponseParser.ParseOrThrow<FactusInvoiceXmlResponse>(response, content);
    }

    public Task<FactusEmailContentResponse?> GetEmailContentAsync(
        string number,
        CancellationToken cancellationToken = default)
    {
        return _httpClient.GetFromFactusJsonAsync<FactusEmailContentResponse>(
            $"{FactusRoutes.Bills}/{Uri.EscapeDataString(number)}/email-content",
            cancellationToken);
    }

    public Task<FactusRadianEventsResponse?> GetRadianEventsAsync(
        string number,
        CancellationToken cancellationToken = default)
    {
        return _httpClient.GetFromFactusJsonAsync<FactusRadianEventsResponse>(
            $"{FactusRoutes.Bills}/{Uri.EscapeDataString(number)}/radian/events",
            cancellationToken);
    }

    public async Task<FactusRadianEventResponse?> EmitRadianEventAsync(
        string number,
        string eventType,
        FactusRadianEventRequest request,
        CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.PostAsFactusJsonAsync(
            $"{FactusRoutes.Bills}/{Uri.EscapeDataString(number)}/radian/events/{Uri.EscapeDataString(eventType)}",
            request,
            cancellationToken);

        var content = await response.Content.ReadAsStringAsync(cancellationToken);

        return FactusResponseParser.ParseOrThrow<FactusRadianEventResponse>(response, content);
    }

    public async Task<FactusInvoiceResponse?> ImportInvoiceAsync(
        ImportInvoiceRequest request,
        CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.PostAsFactusJsonAsync(
            FactusRoutes.BillsImport,
            request,
            cancellationToken);
        var content = await response.Content.ReadAsStringAsync(cancellationToken);

        return FactusResponseParser.ParseOrThrow<FactusInvoiceResponse>(response, content);
    }
}
