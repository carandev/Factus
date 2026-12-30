using Factus.SDK.Clients;
using Factus.SDK.Contracts;
using Factus.SDK.Models.Auth;
using Microsoft.Extensions.DependencyInjection;

namespace Factus.SDK.Tests;

public class FactusTokenProviderTests
{
    private sealed class CountingAuthClient : IFactusAuthClient
    {
        public static int ConstructedCount;
        private readonly int _instanceId = Interlocked.Increment(ref ConstructedCount);

        public Task<FactusAuthResponse> AuthenticateAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(new FactusAuthResponse
            {
                AccessToken = $"token-{_instanceId}",
                ExpiresIn = 0 // expires immediately, forces a refresh on every call
            });

        public Task<FactusAuthResponse> RefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException("This double never issues a refresh token, so refresh is never expected here.");
    }

    private sealed class SlowAuthClient : IFactusAuthClient
    {
        public static int CallCount;

        public async Task<FactusAuthResponse> AuthenticateAsync(CancellationToken cancellationToken = default)
        {
            Interlocked.Increment(ref CallCount);
            await Task.Delay(50, cancellationToken);
            return new FactusAuthResponse { AccessToken = "token", ExpiresIn = 3600 };
        }

        public Task<FactusAuthResponse> RefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException("This double never issues a refresh token, so refresh is never expected here.");
    }

    [Fact]
    public async Task GetAccessTokenAsync_ResolvesAuthClientFreshPerRefresh_NotCapturedAtConstruction()
    {
        CountingAuthClient.ConstructedCount = 0;

        var services = new ServiceCollection();
        services.AddTransient<IFactusAuthClient, CountingAuthClient>();
        services.AddSingleton<IFactusTokenProvider>(sp => new FactusTokenProvider(sp.GetRequiredService<IFactusAuthClient>));
        using var provider = services.BuildServiceProvider();

        var tokenProvider = provider.GetRequiredService<IFactusTokenProvider>();

        var token1 = await tokenProvider.GetAccessTokenAsync();
        var token2 = await tokenProvider.GetAccessTokenAsync();

        Assert.NotEqual(token1, token2);
        Assert.True(
            CountingAuthClient.ConstructedCount >= 2,
            $"Expected a fresh IFactusAuthClient per refresh (captive-dependency fix), but only {CountingAuthClient.ConstructedCount} instance(s) were constructed.");
    }

    [Fact]
    public async Task GetAccessTokenAsync_ConcurrentCalls_AuthenticatesOnlyOnce()
    {
        SlowAuthClient.CallCount = 0;

        var services = new ServiceCollection();
        services.AddTransient<IFactusAuthClient, SlowAuthClient>();
        services.AddSingleton<IFactusTokenProvider>(sp => new FactusTokenProvider(sp.GetRequiredService<IFactusAuthClient>));
        using var provider = services.BuildServiceProvider();

        var tokenProvider = provider.GetRequiredService<IFactusTokenProvider>();

        var tasks = Enumerable.Range(0, 10).Select(_ => tokenProvider.GetAccessTokenAsync());
        await Task.WhenAll(tasks);

        Assert.Equal(1, SlowAuthClient.CallCount);
    }

    private sealed class TrackingAuthClient : IFactusAuthClient
    {
        public int AuthenticateCallCount;
        public int RefreshCallCount;
        public string? LastRefreshTokenUsed;
        public bool ThrowOnRefresh;

        public Task<FactusAuthResponse> AuthenticateAsync(CancellationToken cancellationToken = default)
        {
            AuthenticateCallCount++;
            return Task.FromResult(new FactusAuthResponse
            {
                AccessToken = $"access-from-auth-{AuthenticateCallCount}",
                RefreshToken = "rt-1",
                ExpiresIn = 0
            });
        }

        public Task<FactusAuthResponse> RefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default)
        {
            RefreshCallCount++;
            LastRefreshTokenUsed = refreshToken;

            if (ThrowOnRefresh)
                throw new HttpRequestException("refresh token expired");

            return Task.FromResult(new FactusAuthResponse
            {
                AccessToken = $"access-from-refresh-{RefreshCallCount}",
                RefreshToken = "rt-1",
                ExpiresIn = 0
            });
        }
    }

    [Fact]
    public async Task GetAccessTokenAsync_WhenRefreshTokenAvailable_UsesRefreshInsteadOfFullAuth()
    {
        var services = new ServiceCollection();
        var authClient = new TrackingAuthClient();
        services.AddSingleton<IFactusAuthClient>(authClient);
        services.AddSingleton<IFactusTokenProvider>(sp => new FactusTokenProvider(sp.GetRequiredService<IFactusAuthClient>));
        using var provider = services.BuildServiceProvider();
        var tokenProvider = provider.GetRequiredService<IFactusTokenProvider>();

        await tokenProvider.GetAccessTokenAsync();
        await tokenProvider.GetAccessTokenAsync();

        Assert.Equal(1, authClient.AuthenticateCallCount);
        Assert.Equal(1, authClient.RefreshCallCount);
        Assert.Equal("rt-1", authClient.LastRefreshTokenUsed);
    }

    [Fact]
    public async Task GetAccessTokenAsync_WhenRefreshFails_FallsBackToFullAuthenticate()
    {
        var services = new ServiceCollection();
        var authClient = new TrackingAuthClient { ThrowOnRefresh = true };
        services.AddSingleton<IFactusAuthClient>(authClient);
        services.AddSingleton<IFactusTokenProvider>(sp => new FactusTokenProvider(sp.GetRequiredService<IFactusAuthClient>));
        using var provider = services.BuildServiceProvider();
        var tokenProvider = provider.GetRequiredService<IFactusTokenProvider>();

        await tokenProvider.GetAccessTokenAsync();
        var token = await tokenProvider.GetAccessTokenAsync();

        Assert.Equal(1, authClient.RefreshCallCount);
        Assert.Equal(2, authClient.AuthenticateCallCount);
        Assert.StartsWith("access-from-auth-", token);
    }
}
