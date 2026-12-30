using System.Net;

namespace Factus.SDK.Helpers;

/// <summary>
/// Repite las consultas que fallan por un problema pasajero. Solo los GET: si se corta la respuesta de
/// una creación, el documento pudo quedar emitido y repetirla lo duplicaría.
/// </summary>
internal sealed class FactusRetryHandler : DelegatingHandler
{
    private const int MaxRetries = 2;

    /// <summary>Si Factus pide esperar más que esto, se entrega el error en lugar de bloquear a quien llama.</summary>
    private static readonly TimeSpan MaxDelay = TimeSpan.FromSeconds(10);

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (request.Method != HttpMethod.Get)
            return await base.SendAsync(request, cancellationToken);

        for (var attempt = 0; ; attempt++)
        {
            TimeSpan delay;

            try
            {
                var response = await base.SendAsync(request, cancellationToken);
                delay = DelayFor(response, attempt);

                if (attempt == MaxRetries || !IsTransient(response.StatusCode) || delay > MaxDelay)
                    return response;

                response.Dispose();
            }
            catch (HttpRequestException) when (attempt < MaxRetries)
            {
                delay = Backoff(attempt);
            }

            await Task.Delay(delay, cancellationToken);
        }
    }

    private static bool IsTransient(HttpStatusCode status) => status is HttpStatusCode.TooManyRequests
        or HttpStatusCode.BadGateway
        or HttpStatusCode.ServiceUnavailable
        or HttpStatusCode.GatewayTimeout;

    private static TimeSpan DelayFor(HttpResponseMessage response, int attempt)
    {
        var retryAfter = response.Headers.RetryAfter;
        var requested = retryAfter?.Delta ?? retryAfter?.Date - DateTimeOffset.UtcNow;

        return requested is { } delay
            ? delay > TimeSpan.Zero ? delay : TimeSpan.Zero
            : Backoff(attempt);
    }

    // La parte aleatoria evita que varias consultas fallidas se repitan todas a la vez.
    private static TimeSpan Backoff(int attempt) =>
        TimeSpan.FromMilliseconds(400 * Math.Pow(2, attempt) + Random.Shared.Next(200));
}
