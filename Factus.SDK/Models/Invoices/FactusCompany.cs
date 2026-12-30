namespace Factus.SDK.Models.Invoices;

public sealed class FactusCompany
{
    public string? UrlLogo { get; set; }
    public string Nit { get; set; } = string.Empty;
    public string Dv { get; set; } = string.Empty;
    public string EconomicActivity { get; set; } = string.Empty;
    public FactusEstablishment Establishment { get; set; } = new();
}