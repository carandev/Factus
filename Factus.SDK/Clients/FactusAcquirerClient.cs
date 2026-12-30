using Factus.SDK.Contracts;
using Factus.SDK.Helpers;
using Factus.SDK.Models.Acquirers;
using Factus.SDK.Utils;

namespace Factus.SDK.Clients;

public sealed class FactusAcquirerClient : IFactusAcquirerClient
{
    private readonly HttpClient _httpClient;

    public FactusAcquirerClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public Task<FactusAcquirerResponse?> GetAcquirerAsync(
        string identificationDocumentCode,
        string identificationNumber,
        CancellationToken cancellationToken = default)
    {
        var query =
            $"identification_document_code={Uri.EscapeDataString(identificationDocumentCode)}" +
            $"&identification_number={Uri.EscapeDataString(identificationNumber)}";

        return _httpClient.GetFromFactusJsonAsync<FactusAcquirerResponse>(
            $"{FactusRoutes.DianAcquirer}?{query}",
            cancellationToken);
    }
}
