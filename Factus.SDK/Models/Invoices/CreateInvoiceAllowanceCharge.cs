namespace Factus.SDK.Models.Invoices;

/// <summary>
/// Descuento o recargo para CreateInvoiceRequest.
/// </summary>
public sealed class CreateInvoiceAllowanceCharge
{
    /// <summary>
    /// Código del tipo de descuento o recargo.
    /// </summary>
    public string ConceptType { get; set; } = string.Empty;

    /// <summary>
    /// True = recargo, False = descuento.
    /// </summary>
    public bool IsSurcharge { get; set; }

    /// <summary>
    /// Razón del descuento o recargo.
    /// </summary>
    public string Reason { get; set; } = string.Empty;

    /// <summary>
    /// Base sobre la cual se calcula.
    /// </summary>
    public string BaseAmount { get; set; } = string.Empty;

    /// <summary>
    /// Valor del descuento o recargo.
    /// </summary>
    public string Amount { get; set; } = string.Empty;
}