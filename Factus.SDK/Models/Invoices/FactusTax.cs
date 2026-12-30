namespace Factus.SDK.Models.Invoices;

public sealed class FactusTax
{
    public FactusCodeName Tribute { get; set; } = new();
    public bool IsExcluded { get; set; }
    public List<FactusTaxRate> Rates { get; set; } = [];
}