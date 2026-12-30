namespace Factus.SDK.Models.Invoices;

/// <summary>
/// Detalle de pago para CreateInvoiceRequest.
/// </summary>
public sealed class CreateInvoicePaymentDetail
{
    /// <summary>
    /// Código de la forma de pago. Ej: 1 (contado), 2 (crédito).
    /// </summary>
    public string PaymentForm { get; set; } = string.Empty;

    /// <summary>
    /// Código del método de pago.
    /// </summary>
    public string PaymentMethodCode { get; set; } = string.Empty;

    /// <summary>
    /// Código de referencia del pago.
    /// </summary>
    public string? ReferenceCode { get; set; }

    /// <summary>
    /// Monto pagado.
    /// </summary>
    public string Amount { get; set; } = string.Empty;

    /// <summary>
    /// Fecha de vencimiento (YYYY-MM-DD). Requerido si es pago a crédito.
    /// </summary>
    public string? DueDate { get; set; }
}