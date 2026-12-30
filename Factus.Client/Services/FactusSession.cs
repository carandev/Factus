using System.Reflection;
using System.Runtime.ExceptionServices;
using Factus.SDK.Contracts;
using Factus.SDK.Helpers;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

namespace Factus.Client.Services;

public sealed class FactusCredentials
{
    public string ClientId { get; set; } = string.Empty;
    public string ClientSecret { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;

    public bool IsComplete => new[] { ClientId, ClientSecret, Username, Password }.All(v => !string.IsNullOrWhiteSpace(v));
}

/// <summary>Resultado de ejecutar una operación del SDK.</summary>
public sealed record OperationResult(
    object? Value,
    HttpTraceEntry? Trace,
    string? Error,
    IReadOnlyList<ContractDifference> Differences)
{
    // El SDK devuelve los cuerpos de error que comparten la forma de la respuesta, así que el
    // código HTTP es el que decide si la operación funcionó.
    public bool IsSuccess => Error is null && Trace is not { IsSuccess: false };
}

/// <summary>
/// Conexión de una pestaña con Factus. Cada una arma su propio contenedor con el SDK: las
/// credenciales y el token no se comparten entre usuarios.
/// </summary>
public sealed class FactusSession(IConfiguration configuration, ProtectedSessionStorage storage) : IAsyncDisposable
{
    private const string StorageKey = "factus-credenciales";

    private readonly Dictionary<string, OperationResult> _results = [];
    private ServiceProvider? _services;

    public event Action? Changed;

    public string BaseUrl { get; } = configuration["Factus:BaseUrl"] ?? "https://api-sandbox.factus.com.co";

    public string? Username { get; private set; }

    public bool IsConnected => _services is not null;

    /// <summary>Último resultado de cada operación en esta sesión.</summary>
    public IReadOnlyDictionary<string, OperationResult> Results => _results;

    public async Task ConnectAsync(FactusCredentials credentials, bool remember)
    {
        var services = BuildServices(credentials);

        try
        {
            // Pide el token por el SDK: si las credenciales no sirven, falla aquí.
            await services.GetRequiredService<IFactusTokenProvider>().GetAccessTokenAsync();
        }
        catch
        {
            await services.DisposeAsync();
            throw;
        }

        if (_services is not null)
            await _services.DisposeAsync();

        _services = services;
        Username = credentials.Username;
        _results.Clear();

        if (remember)
            await storage.SetAsync(StorageKey, credentials);
        else
            await storage.DeleteAsync(StorageKey);

        Changed?.Invoke();
    }

    /// <summary>Reconecta tras recargar la página, si se pidió recordar las credenciales.</summary>
    public async Task<bool> TryRestoreAsync()
    {
        if (IsConnected)
            return true;

        try
        {
            var stored = await storage.GetAsync<FactusCredentials>(StorageKey);
            if (stored is not { Success: true, Value: { IsComplete: true } credentials })
                return false;

            await ConnectAsync(credentials, remember: true);
            return true;
        }
        catch (Exception ex) when (ex is HttpRequestException or System.Security.Cryptography.CryptographicException or System.Text.Json.JsonException or TaskCanceledException)
        {
            return false;
        }
    }

    public async Task DisconnectAsync()
    {
        await storage.DeleteAsync(StorageKey);
        await DisposeAsync();
        Username = null;
        _results.Clear();
        Changed?.Invoke();
    }

    public T GetClient<T>() where T : notnull => Services.GetRequiredService<T>();

    public async Task<OperationResult> ExecuteAsync(Operation operation, object?[] arguments)
    {
        var trace = Services.GetRequiredService<HttpTrace>().Begin();
        object? value = null;
        string? error = null;

        try
        {
            value = await InvokeAsync(operation, arguments);
        }
        catch (Exception ex) when (ex is HttpRequestException or System.Text.Json.JsonException or InvalidOperationException or TaskCanceledException or ArgumentException)
        {
            error = ex.Message;
        }

        var differences = trace.Entry is { IsSuccess: true } entry
            ? ContractComparer.Compare(entry.ResponseBody, operation.ResponseType)
            : [];

        var result = new OperationResult(value, trace.Entry, error, differences);
        _results[operation.Key] = result;
        Changed?.Invoke();
        return result;
    }

    public async ValueTask DisposeAsync()
    {
        if (_services is not null)
            await _services.DisposeAsync();

        _services = null;
    }

    private ServiceProvider Services => _services ?? throw new InvalidOperationException("No hay una sesión de Factus activa.");

    private async Task<object?> InvokeAsync(Operation operation, object?[] arguments)
    {
        var client = Services.GetRequiredService(operation.ClientType);
        Task task;

        try
        {
            task = (Task)operation.Method.Invoke(client, [.. arguments, CancellationToken.None])!;
        }
        catch (TargetInvocationException ex) when (ex.InnerException is not null)
        {
            ExceptionDispatchInfo.Throw(ex.InnerException);
            throw;
        }

        await task;
        return task.GetType().GetProperty(nameof(Task<object>.Result))!.GetValue(task);
    }

    private ServiceProvider BuildServices(FactusCredentials credentials)
    {
        var services = new ServiceCollection();
        services.AddSingleton<HttpTrace>();
        services.AddTransient<HttpTraceHandler>();
        services.ConfigureHttpClientDefaults(http => http.AddHttpMessageHandler<HttpTraceHandler>());
        services.AddFactusSdk(options =>
        {
            options.BaseUrl = BaseUrl;
            options.ClientId = credentials.ClientId.Trim();
            options.ClientSecret = credentials.ClientSecret.Trim();
            options.Username = credentials.Username.Trim();
            options.Password = credentials.Password;
        });

        return services.BuildServiceProvider();
    }
}
