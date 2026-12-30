namespace Factus.SDK.Models.Invoices;

/// <summary>
/// Detalle de anticipo para CreateInvoiceRequest.
/// </summary>
public sealed class CreateInvoicePrepaymentDetail
{
    /// <summary>
    /// Código de referencia del anticipo.
    /// </summary>
    public string ReferenceCode { get; set; } = string.Empty;

    /// <summary>
    /// Fecha de recepción del anticipo (YYYY-MM-DD).
    /// </summary>
    public string ReceivedDate { get; set; } = string.Empty;

    /// <summary>
    /// Monto del anticipo.
    /// </summary>
    public string Amount { get; set; } = string.Empty;

    /// <summary>
    /// Nota adicional.
    /// </summary>
    public string? Note { get; set; }

    /// <summary>
    /// Código del concepto del anticipo o recaudo previo. Requerido para SS-CUFE y SS-Reporte.
    /// </summary>
    public string? ConceptCode { get; set; }
}