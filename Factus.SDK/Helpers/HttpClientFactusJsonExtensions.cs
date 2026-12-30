using Factus.SDK.Utils;
using System.Net.Http.Json;
using System.Text.Json;

namespace Factus.SDK.Helpers;

internal static class HttpClientFactusJsonExtensions
{
    public static async Task<T?> GetFromFactusJsonAsync<T>(
        this HttpClient httpClient,
        string requestUri,
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.GetAsync(requestUri, cancellationToken);
        var content = await response.Content.ReadAsStringAsync(cancellationToken);
        return FactusResponseParser.ParseOrThrow<T>(response, content);
    }

    public static Task<HttpResponseMessage> PostAsFactusJsonAsync<T>(
        this HttpClient httpClient,
        string requestUri,
        T value,
        CancellationToken cancellationToken = default)
    {
        return httpClient.PostAsJsonAsync(requestUri, value, FactusJson.Default, cancellationToken);
    }

    public static Task<HttpResponseMessage> PutAsFactusJsonAsync<T>(
        this HttpClient httpClient,
        string requestUri,
        T value,
        CancellationToken cancellationToken = default)
    {
        return httpClient.PutAsJsonAsync(requestUri, value, FactusJson.Default, cancellationToken);
    }

    public static async Task<T?> DeleteFromFactusJsonAsync<T>(
        this HttpClient httpClient,
        string requestUri,
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.DeleteAsync(requestUri, cancellationToken);
        var content = await response.Content.ReadAsStringAsync(cancellationToken);
        return FactusResponseParser.ParseOrThrow<T>(response, content);
    }

    public static async Task<T?> PatchAsFactusJsonAsync<T>(
        this HttpClient httpClient,
        string requestUri,
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PatchAsync(requestUri, content: null, cancellationToken);
        var content = await response.Content.ReadAsStringAsync(cancellationToken);
        return FactusResponseParser.ParseOrThrow<T>(response, content);
    }

    public static async Task<TResponse?> PatchAsFactusJsonAsync<TResponse, TBody>(
        this HttpClient httpClient,
        string requestUri,
        TBody value,
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PatchAsJsonAsync(requestUri, value, FactusJson.Default, cancellationToken);
        var content = await response.Content.ReadAsStringAsync(cancellationToken);
        return FactusResponseParser.ParseOrThrow<TResponse>(response, content);
    }
}