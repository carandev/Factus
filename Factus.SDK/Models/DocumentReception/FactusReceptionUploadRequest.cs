namespace Factus.SDK.Models.DocumentReception;

/// <summary>
/// Solicitud para cargar una factura electrónica recibida de un proveedor.
/// </summary>
public sealed class FactusReceptionUploadRequest
{
    /// <summary>
    /// CUFE de la factura electrónica a cargar.
    /// </summary>
    public string TrackId { get; set; } = string.Empty;
}
