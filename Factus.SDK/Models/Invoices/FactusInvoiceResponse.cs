namespace Factus.SDK.Models.Invoices;

public sealed class FactusInvoiceResponse
{
    public string Status { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public FactusInvoiceData Data { get; set; } = new();
}