using Factus.SDK.Models.Auth;
using System.Net.Http.Headers;
using System.Text.Json;
using Factus.SDK.Contracts;
using Factus.SDK.Exceptions;
using Microsoft.Extensions.Options;
using Factus.SDK.Utils;

namespace Factus.SDK.Clients;

public sealed class FactusAuthClient : IFactusAuthClient
{
    private readonly HttpClient _httpClient;
    private readonly FactusOptions _options;

    public FactusAuthClient(HttpClient httpClient, IOptions<FactusOptions> options)
    {
        _httpClient = httpClient;
        _options = options.Value;
    }

    public async Task<FactusAuthResponse> AuthenticateAsync(CancellationToken cancellationToken = default)
    {
        using var form = new MultipartFormDataContent();
        form.Add(new StringContent("password"), "grant_type");
        form.Add(new StringContent(_options.ClientId), "client_id");
        form.Add(new StringContent(_options.ClientSecret), "client_secret");
        form.Add(new StringContent(_options.Username), "username");
        form.Add(new StringContent(_options.Password), "password");

        return await SendTokenRequestAsync(form, cancellationToken);
    }

    public async Task<FactusAuthResponse> RefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default)
    {
        using var form = new MultipartFormDataContent();
        form.Add(new StringContent("refresh_token"), "grant_type");
        form.Add(new StringContent(_options.ClientId), "client_id");
        form.Add(new StringContent(_options.ClientSecret), "client_secret");
        form.Add(new StringContent(refreshToken), "refresh_token");

        return await SendTokenRequestAsync(form, cancellationToken);
    }

    private async Task<FactusAuthResponse> SendTokenRequestAsync(HttpContent form, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "/oauth/token");
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        request.Content = form;

        using var response = await _httpClient.SendAsync(request, cancellationToken);
        var content = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
            throw new FactusAuthenticationException(response.StatusCode, content);

        var result = JsonSerializer.Deserialize<FactusAuthResponse>(content, FactusJson.Default);

        return result ?? throw new InvalidOperationException("No fue posible deserializar la respuesta de autenticación.");
    }
}