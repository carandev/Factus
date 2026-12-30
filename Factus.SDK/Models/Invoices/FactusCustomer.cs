namespace Factus.SDK.Models.Invoices;

public sealed class FactusCustomer
{
    /// <summary>
    /// Responsabilidades fiscales. Solo llegan al consultar el documento.
    /// </summary>
    public List<FactusCodeName> Responsibilities { get; set; } = [];

    public FactusCodeName IdentificationDocument { get; set; } = new();
    public string Identification { get; set; } = string.Empty;
    public string? Dv { get; set; }
    public string? GraphicRepresentationName { get; set; }
    public string? TradeName { get; set; }
    public string? Company { get; set; }
    public string? Names { get; set; }
    public string? Address { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public FactusCodeName LegalOrganization { get; set; } = new();
    public FactusCodeName Tribute { get; set; } = new();
    public FactusCodeName? Country { get; set; }
    public FactusMunicipality? Municipality { get; set; }
}