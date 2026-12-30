namespace Factus.SDK.Models.DocumentReception;

/// <summary>
/// Respuesta de emisión de un evento RADIAN sobre una factura recibida.
/// Factus no publica un ejemplo de response para este endpoint.
/// </summary>
public sealed class FactusReceptionEventResponse
{
    public string Status { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public object? Data { get; set; }
}
