using System.Text.Json;

namespace Factus.SDK.Models.Invoices;

public sealed class FactusInvoiceItem
{
    /// <summary>
    /// Muestra comercial, si el item se entrega sin cobro.
    /// </summary>
    public JsonElement? CommercialSample { get; set; }

    public JsonElement? SellerIdentification { get; set; }

    public List<string> BrandNames { get; set; } = [];

    public List<string> ModelNames { get; set; } = [];

    /// <summary>
    /// Fecha de adquisición. Solo en documentos soporte.
    /// </summary>
    public FactusItemPeriod? Period { get; set; }

    public FactusCodeName? SchemeId { get; set; }

    public FactusCodeName? CollectionConcept { get; set; }
    public string? Note { get; set; }
    public FactusInvoiceMandate? Mandate { get; set; }
    public List<FactusInvoiceAdditionalProperty> AdditionalProperties { get; set; } = [];
    public string CodeReference { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Quantity { get; set; } = string.Empty;
    public FactusCodeName UnitMeasure { get; set; } = new();
    public FactusCodeName StandardCode { get; set; } = new();
    public string DiscountRate { get; set; } = string.Empty;
    public string Discount { get; set; } = string.Empty;
    public string GrossValue { get; set; } = string.Empty;
    public List<FactusTax> Taxes { get; set; } = [];
    public List<FactusWithholdingTax> WithholdingTaxes { get; set; } = [];
    public string Price { get; set; } = string.Empty;
    public string Total { get; set; } = string.Empty;
}

/// <summary>Período de adquisición de un item de documento soporte.</summary>
public sealed class FactusItemPeriod
{
    public string? StartDate { get; set; }
    public FactusCodeName? GenerationMode { get; set; }
}
