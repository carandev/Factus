namespace Factus.SDK.Models.Invoices;

/// <summary>
/// Respuesta del API al eliminar una factura.
/// </summary>
public sealed class FactusInvoiceDeleteResponse
{
    /// <summary>
    /// Estado de la operación (OK, Error, etc).
    /// </summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>
    /// Mensaje descriptivo del resultado.
    /// </summary>
    public string Message { get; set; } = string.Empty;
}