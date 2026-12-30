using System.Net;

namespace Factus.SDK.Exceptions;

/// <summary>Factus no entregó el token: normalmente, las credenciales de la cuenta no son válidas.</summary>
public sealed class FactusAuthenticationException(HttpStatusCode statusCode, string responseBody)
    : FactusApiException(statusCode, responseBody);
