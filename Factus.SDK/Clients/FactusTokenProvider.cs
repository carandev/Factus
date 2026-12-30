using Factus.SDK.Contracts;

namespace Factus.SDK.Clients;

public class FactusTokenProvider : IFactusTokenProvider
{
    private readonly Func<IFactusAuthClient> _authClient;
    private readonly SemaphoreSlim _lock = new(1, 1);

    private string? _accessToken;
    private string? _refreshToken;
    private DateTimeOffset _expiresAt = DateTimeOffset.MinValue;

    // Este proveedor vive tanto como la aplicación. Pide un IFactusAuthClient nuevo en cada renovación
    // para no retener un HttpClient y dejar que IHttpClientFactory rote sus conexiones.
    public FactusTokenProvider(Func<IFactusAuthClient> authClient)
    {
        _authClient = authClient;
    }

    public async Task<string> GetAccessTokenAsync(CancellationToken cancellationToken = default)
    {
        if (!string.IsNullOrWhiteSpace(_accessToken) && _expiresAt > DateTimeOffset.UtcNow.AddMinutes(1))
            return _accessToken;

        await _lock.WaitAsync(cancellationToken);
        try
        {
            if (!string.IsNullOrWhiteSpace(_accessToken) && _expiresAt > DateTimeOffset.UtcNow.AddMinutes(1))
                return _accessToken;

            var auth = await AuthenticateOrRefreshAsync(_authClient(), cancellationToken);

            _accessToken = auth.AccessToken;
            _refreshToken = string.IsNullOrWhiteSpace(auth.RefreshToken) ? _refreshToken : auth.RefreshToken;
            _expiresAt = DateTimeOffset.UtcNow.AddSeconds(auth.ExpiresIn);

            return _accessToken;
        }
        finally
        {
            _lock.Release();
        }
    }

    private async Task<Factus.SDK.Models.Auth.FactusAuthResponse> AuthenticateOrRefreshAsync(
        IFactusAuthClient authClient,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(_refreshToken))
            return await authClient.AuthenticateAsync(cancellationToken);

        try
        {
            return await authClient.RefreshTokenAsync(_refreshToken, cancellationToken);
        }
        catch (HttpRequestException)
        {
            // Refresh token expired/revoked — fall back to a full login.
            return await authClient.AuthenticateAsync(cancellationToken);
        }
    }
}