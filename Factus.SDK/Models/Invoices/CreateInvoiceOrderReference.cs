namespace Factus.SDK.Models.Invoices;

/// <summary>
/// Orden de pedido para CreateInvoiceRequest.
/// </summary>
public sealed class CreateInvoiceOrderReference
{
    /// <summary>
    /// Código de referencia de la orden.
    /// </summary>
    public string ReferenceCode { get; set; } = string.Empty;

    /// <summary>
    /// Fecha de emisión (YYYY-MM-DD).
    /// </summary>
    public string? IssueDate { get; set; }
}