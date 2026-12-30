namespace Factus.SDK.Models.Invoices;

public sealed class FactusNumberingRange
{
    public string Prefix { get; set; } = string.Empty;
    public int From { get; set; }
    public int To { get; set; }
    public string ResolutionNumber { get; set; } = string.Empty;
    public string StartDate { get; set; } = string.Empty;
    public string EndDate { get; set; } = string.Empty;
    public int Months { get; set; }
}