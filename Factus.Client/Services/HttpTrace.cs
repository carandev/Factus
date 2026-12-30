using System.Diagnostics;

namespace Factus.Client.Services;

/// <summary>Petición hecha por el SDK, tal como viajó por la red.</summary>
public sealed record HttpTraceEntry(
    string Method,
    string Url,
    string? RequestBody,
    int StatusCode,
    string ResponseBody,
    TimeSpan Elapsed)
{
    public bool IsSuccess => StatusCode is >= 200 and < 300;
}

/// <summary>Guarda la última petición de cada operación en curso.</summary>
public sealed class HttpTrace
{
    // AsyncLocal: dos operaciones simultáneas no se mezclan las trazas.
    private readonly AsyncLocal<Holder?> _current = new();

    public Holder Begin() => _current.Value = new Holder();

    internal void Record(HttpTraceEntry entry)
    {
        if (_current.Value is { } holder)
            holder.Entry = entry;
    }

    public sealed class Holder
    {
        public HttpTraceEntry? Entry { get; internal set; }
    }
}

/// <summary>
/// Captura lo enviado y recibido por el SDK para mostrarlo junto al resultado tipado.
/// Las llamadas a /oauth/token se omiten: llevan las credenciales y los tokens.
/// </summary>
public sealed class HttpTraceHandler(HttpTrace trace) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (request.RequestUri?.AbsolutePath == "/oauth/token")
            return await base.SendAsync(request, cancellationToken);

        var requestBody = request.Content switch
        {
            null => null,
            MultipartContent => "(archivo multipart)",
            var content => await content.ReadAsStringAsync(cancellationToken)
        };

        var watch = Stopwatch.StartNew();
        var response = await base.SendAsync(request, cancellationToken);

        await response.Content.LoadIntoBufferAsync(cancellationToken);
        var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

        trace.Record(new HttpTraceEntry(
            request.Method.Method,
            request.RequestUri?.PathAndQuery ?? string.Empty,
            requestBody,
            (int)response.StatusCode,
            responseBody,
            watch.Elapsed));

        return response;
    }
}
