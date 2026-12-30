using System.Collections.Concurrent;
using Factus.SDK.Contracts;
using Factus.SDK.Helpers;
using Factus.SDK.Utils;
using Microsoft.Extensions.Http;
using Microsoft.Extensions.Options;

namespace Factus.SDK.Clients;

internal sealed class FactusClientFactory(
    IHttpMessageHandlerFactory handlers,
    IOptionsMonitor<HttpClientFactoryOptions> httpOptions) : IFactusClientFactory
{
    // La clave incluye los secretos: si una cuenta cambia de contraseña, no reutiliza el token anterior.
    private readonly ConcurrentDictionary<Account, FactusTokenProvider> _tokens = new();

    public IFactusClient Create(FactusOptions account)
    {
        ArgumentNullException.ThrowIfNull(account);
        var baseUrl = Validate(account);

        // Copia: FactusOptions se puede modificar después de crear el cliente.
        var key = new Account(account.BaseUrl, account.ClientId, account.ClientSecret, account.Username, account.Password);

        // GetOrAdd puede construir más de un proveedor a la vez, pero todos reciben el mismo.
        var tokens = _tokens.GetOrAdd(key, static (key, state) =>
            new FactusTokenProvider(() => state.Factory.CreateAuth(state.BaseUrl, key)), (Factory: this, BaseUrl: baseUrl));

        return new FactusClient(
            () => CreateHttp(baseUrl, new FactusAuthHeaderHandler(tokens) { InnerHandler = CreateHandler() }),
            () => CreateAuth(baseUrl, key),
            tokens);
    }

    private FactusAuthClient CreateAuth(Uri baseUrl, Account account) =>
        new(CreateHttp(baseUrl, CreateHandler()), Options.Create(new FactusOptions
        {
            BaseUrl = account.BaseUrl,
            ClientId = account.ClientId,
            ClientSecret = account.ClientSecret,
            Username = account.Username,
            Password = account.Password
        }));

    private HttpMessageHandler CreateHandler() => handlers.CreateHandler(ServiceCollectionExtensions.HttpClientName);

    // La autenticación depende de la cuenta, y los handlers de IHttpClientFactory se comparten por
    // nombre: por eso el HttpClient se arma aquí, sobre el handler compartido.
    private HttpClient CreateHttp(Uri baseUrl, HttpMessageHandler handler)
    {
        var http = new HttpClient(handler, disposeHandler: false);

        foreach (var configure in httpOptions.Get(ServiceCollectionExtensions.HttpClientName).HttpClientActions)
            configure(http);

        http.BaseAddress = baseUrl;
        return http;
    }

    private static Uri Validate(FactusOptions account)
    {
        string[] missing =
        [
            .. new[]
            {
                (Name: nameof(FactusOptions.ClientId), Value: account.ClientId),
                (Name: nameof(FactusOptions.ClientSecret), Value: account.ClientSecret),
                (Name: nameof(FactusOptions.Username), Value: account.Username),
                (Name: nameof(FactusOptions.Password), Value: account.Password)
            }.Where(field => string.IsNullOrWhiteSpace(field.Value)).Select(field => field.Name)
        ];

        if (missing.Length > 0)
            throw new ArgumentException($"Faltan credenciales de Factus: {string.Join(", ", missing)}.", nameof(account));

        return Uri.TryCreate(account.BaseUrl, UriKind.Absolute, out var url) && url.Scheme is ("https" or "http")
            ? url
            : throw new ArgumentException($"La URL de Factus no es válida: «{account.BaseUrl}».", nameof(account));
    }

    private readonly record struct Account(string BaseUrl, string ClientId, string ClientSecret, string Username, string Password);
}
