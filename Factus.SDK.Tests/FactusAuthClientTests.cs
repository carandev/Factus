using Factus.SDK.Exceptions;
using System.Net;
using Factus.SDK.Clients;
using Factus.SDK.Tests.TestHelpers;
using Factus.SDK.Utils;
using Microsoft.Extensions.Options;

namespace Factus.SDK.Tests;

public class FactusAuthClientTests
{
    [Fact]
    public async Task AuthenticateAsync_OnFailure_SurfacesResponseBodyInException()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.Unauthorized,
            "{\"error\":\"invalid_client\",\"message\":\"Credenciales inválidas\"}");
        var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://example.test") };
        var options = Options.Create(new FactusOptions
        {
            BaseUrl = "https://example.test",
            ClientId = "id",
            ClientSecret = "secret",
            Username = "user",
            Password = "pass"
        });
        var client = new FactusAuthClient(httpClient, options);

        var ex = await Assert.ThrowsAsync<FactusAuthenticationException>(() => client.AuthenticateAsync());

        Assert.Contains("Credenciales inválidas", ex.Message);
    }

    [Fact]
    public async Task RefreshTokenAsync_SendsRefreshTokenGrant_AndReturnsNewTokens()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"token_type\":\"Bearer\",\"expires_in\":3600,\"access_token\":\"new-access\",\"refresh_token\":\"new-refresh\"}");
        var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://example.test") };
        var options = Options.Create(new FactusOptions
        {
            BaseUrl = "https://example.test",
            ClientId = "id",
            ClientSecret = "secret",
            Username = "user",
            Password = "pass"
        });
        var client = new FactusAuthClient(httpClient, options);

        var result = await client.RefreshTokenAsync("old-refresh-token");

        Assert.Equal("new-access", result.AccessToken);
        Assert.Equal("new-refresh", result.RefreshToken);

        var fields = Assert.Single(handler.RequestFormFields);
        Assert.NotNull(fields);
        Assert.Equal("refresh_token", fields!["grant_type"]);
        Assert.Equal("old-refresh-token", fields["refresh_token"]);
        Assert.Equal("id", fields["client_id"]);
        Assert.Equal("secret", fields["client_secret"]);
    }

    [Fact]
    public async Task RefreshTokenAsync_OnFailure_SurfacesResponseBodyInException()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.Unauthorized,
            "{\"error\":\"invalid_grant\",\"message\":\"Refresh token expirado\"}");
        var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://example.test") };
        var options = Options.Create(new FactusOptions
        {
            BaseUrl = "https://example.test",
            ClientId = "id",
            ClientSecret = "secret",
            Username = "user",
            Password = "pass"
        });
        var client = new FactusAuthClient(httpClient, options);

        var ex = await Assert.ThrowsAsync<FactusAuthenticationException>(() => client.RefreshTokenAsync("expired-refresh-token"));

        Assert.Contains("Refresh token expirado", ex.Message);
    }
}
