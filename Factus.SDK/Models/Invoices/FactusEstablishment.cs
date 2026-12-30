namespace Factus.SDK.Models.Invoices;

public sealed class FactusEstablishment
{
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public FactusMunicipality Municipality { get; set; } = new();
}