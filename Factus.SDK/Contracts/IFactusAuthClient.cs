using Factus.SDK.Models.Auth;

namespace Factus.SDK.Contracts;

public interface IFactusAuthClient
{
    Task<FactusAuthResponse> AuthenticateAsync(CancellationToken cancellationToken = default);

    Task<FactusAuthResponse> RefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default);
}