namespace Factus.SDK.Models.Invoices;

/// <summary>Datos del sector salud de una factura.</summary>
public sealed class FactusInvoiceHealth
{
    /// <summary>Código del prestador de servicios de salud.</summary>
    public string? ProviderCode { get; set; }

    public FactusCodeName? PaymentMethod { get; set; }

    public FactusCodeName? Coverage { get; set; }

    public string? ContractNumber { get; set; }

    public string? PolicyNumber { get; set; }

    /// <summary>Causal por la que se factura sin contrato.</summary>
    public FactusCodeName? WithoutContract { get; set; }
}
