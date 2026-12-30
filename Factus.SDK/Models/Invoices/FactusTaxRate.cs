namespace Factus.SDK.Models.Invoices;

public sealed class FactusTaxRate
{
    public string TaxableAmount { get; set; } = string.Empty;
    public string TaxAmount { get; set; } = string.Empty;
    public string Rate { get; set; } = string.Empty;
}