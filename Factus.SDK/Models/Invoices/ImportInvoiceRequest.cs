namespace Factus.SDK.Models.Invoices;

/// <summary>
/// Request para registrar en Factus una factura ya validada por la DIAN desde otro proveedor.
/// Endpoint: POST /v2/bills/import
/// </summary>
public sealed class ImportInvoiceRequest : CreateInvoiceRequest
{
    /// <summary>
    /// Inicializa la solicitud sin envío de correo: la factura ya fue emitida.
    /// </summary>
    public ImportInvoiceRequest()
    {
        SendEmail = false;
    }

    /// <summary>
    /// CUFE con el que la DIAN validó la factura.
    /// </summary>
    public string Cufe { get; set; } = string.Empty;

    /// <summary>
    /// Número de la factura en el sistema de origen, con prefijo.
    /// </summary>
    public string Number { get; set; } = string.Empty;
}
