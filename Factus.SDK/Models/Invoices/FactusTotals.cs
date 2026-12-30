namespace Factus.SDK.Models.Invoices;

public sealed class FactusTotals
{
    public string PrepaymentAmount { get; set; } = string.Empty;
    public string GrossAmount { get; set; } = string.Empty;
    public string TaxableAmount { get; set; } = string.Empty;
    public string TaxAmount { get; set; } = string.Empty;
    public string SurchargeAmount { get; set; } = string.Empty;
    public string Total { get; set; } = string.Empty;
}