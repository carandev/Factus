using Factus.SDK.Contracts;
using Factus.SDK.Helpers;
using Factus.SDK.Models.Subscriptions;
using Factus.SDK.Utils;

namespace Factus.SDK.Clients;

public sealed class FactusSubscriptionClient : IFactusSubscriptionClient
{
    private readonly HttpClient _httpClient;

    public FactusSubscriptionClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public Task<FactusSubscriptionResponse?> GetSubscriptionAsync(CancellationToken cancellationToken = default)
    {
        return _httpClient.GetFromFactusJsonAsync<FactusSubscriptionResponse>(
            FactusRoutes.Subscriptions,
            cancellationToken);
    }
}
