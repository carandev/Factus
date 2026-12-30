namespace Factus.SDK.Models.Invoices;

public sealed class FactusPaymentDetail
{
    public FactusCodeName PaymentForm { get; set; } = new();
    public FactusCodeName PaymentMethod { get; set; } = new();
    public string? ReferenceCode { get; set; }
    public string Amount { get; set; } = string.Empty;
    public string? DueDate { get; set; }
}