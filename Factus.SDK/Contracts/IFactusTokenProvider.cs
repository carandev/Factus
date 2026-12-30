namespace Factus.SDK.Contracts;

public interface IFactusTokenProvider
{
    Task<string> GetAccessTokenAsync(CancellationToken cancellationToken = default);
}