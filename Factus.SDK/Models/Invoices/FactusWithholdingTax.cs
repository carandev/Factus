namespace Factus.SDK.Models.Invoices;

/// <summary>Retención o autorretención de un documento o de uno de sus items.</summary>
public sealed class FactusWithholdingTax
{
    public string TributeCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;

    /// <summary>Tarifas aplicadas. Solo llegan en los items.</summary>
    public List<FactusWithholdingTaxRate> Rates { get; set; } = [];
}

public sealed class FactusWithholdingTaxRate
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Rate { get; set; } = string.Empty;
}
