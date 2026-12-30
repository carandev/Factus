using Factus.SDK.Contracts;
using Factus.SDK.Helpers;
using Factus.SDK.Models.DocumentReception;
using Factus.SDK.Utils;

namespace Factus.SDK.Clients;

public sealed class FactusDocumentReceptionClient : IFactusDocumentReceptionClient
{
    private readonly HttpClient _httpClient;

    public FactusDocumentReceptionClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<FactusReceptionUploadResponse?> UploadReceivedBillAsync(
        FactusReceptionUploadRequest request,
        CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.PostAsFactusJsonAsync(
            FactusRoutes.ReceptionsUpload,
            request,
            cancellationToken);

        var content = await response.Content.ReadAsStringAsync(cancellationToken);

        return FactusResponseParser.ParseOrThrow<FactusReceptionUploadResponse>(response, content);
    }

    public Task<FactusReceivedBillsResponse?> GetReceivedBillsAsync(
        FactusReceivedBillsFilter? filter = null,
        int page = 1,
        CancellationToken cancellationToken = default)
    {
        var filterQuery = filter?.ToQueryString();
        var url = string.IsNullOrEmpty(filterQuery)
            ? $"{FactusRoutes.ReceptionsBills}?page={page}"
            : $"{FactusRoutes.ReceptionsBills}?page={page}&{filterQuery}";

        return _httpClient.GetFromFactusJsonAsync<FactusReceivedBillsResponse>(url, cancellationToken);
    }

    public Task<FactusReceptionEventResponse?> EmitReceptionEventAsync(
        string billId,
        string eventType,
        FactusReceptionEventRequest request,
        CancellationToken cancellationToken = default)
    {
        return _httpClient.PatchAsFactusJsonAsync<FactusReceptionEventResponse, FactusReceptionEventRequest>(
            $"{FactusRoutes.ReceptionsBills}/{Uri.EscapeDataString(billId)}/radian/events/{Uri.EscapeDataString(eventType)}",
            request,
            cancellationToken);
    }

    public Task<FactusReceivedBillResponse?> GetReceivedBillAsync(
        string billId,
        CancellationToken cancellationToken = default)
    {
        return _httpClient.GetFromFactusJsonAsync<FactusReceivedBillResponse>(
            $"{FactusRoutes.ReceptionsBills}/{Uri.EscapeDataString(billId)}",
            cancellationToken);
    }
}
