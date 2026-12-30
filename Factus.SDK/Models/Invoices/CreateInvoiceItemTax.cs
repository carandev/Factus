namespace Factus.SDK.Models.Invoices;

/// <summary>
/// Impuesto aplicable a un item en CreateInvoiceRequest.
/// </summary>
public sealed class CreateInvoiceItemTax
{
    /// <summary>
    /// Código del impuesto.
    /// "01" = IVA, "04" = IC, "03" = ICA, etc.
    /// Ver: <see cref="Enums.TaxCode"/>
    /// </summary>
    public string? Code { get; set; }

    /// <summary>
    /// Porcentaje del impuesto. Se omite cuando el item está excluido. Máximo dos decimales.
    /// Ejemplo: "19.00" para IVA del 19%.
    /// </summary>
    public string? Rate { get; set; }

    /// <summary>
    /// Indica si el item está excluido de impuestos.
    /// </summary>
    public bool? IsExcluded { get; set; }
}

/// <summary>
/// Autorretención aplicable a un item en CreateInvoiceRequest.
/// Son retenciones que el contribuyente se aplica a sí mismo.
/// </summary>
public sealed class CreateInvoiceItemWithholdingTax
{
    /// <summary>
    /// Código de la retención en la fuente.
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// Porcentaje de la retención. Máximo dos decimales.
    /// </summary>
    public string Rate { get; set; } = string.Empty;
}