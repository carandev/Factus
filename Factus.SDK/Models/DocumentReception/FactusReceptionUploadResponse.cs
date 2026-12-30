namespace Factus.SDK.Models.DocumentReception;

/// <summary>
/// Respuesta de carga de una factura recibida.
/// Factus no publica un ejemplo de response para este endpoint — shape mínimo confirmado (status/message).
/// </summary>
public sealed class FactusReceptionUploadResponse
{
    public string Status { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public object? Data { get; set; }
}
