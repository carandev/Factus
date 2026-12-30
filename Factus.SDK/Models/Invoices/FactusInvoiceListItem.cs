namespace Factus.SDK.Models.Invoices;

public sealed class FactusInvoiceListItem
{
    public List<FactusPaymentDetail> PaymentDetails { get; set; } = [];

    public string ApiClientName { get; set; } = string.Empty;
    public string Number { get; set; } = string.Empty;
    public FactusCodeName Document { get; set; } = new();
    public FactusCodeName OperationType { get; set; } = new();
    public string ReferenceCode { get; set; } = string.Empty;
    public FactusCustomer Customer { get; set; } = new();
    public string Total { get; set; } = string.Empty;
    public Dictionary<string, string>? Errors { get; set; }
    public bool SendEmail { get; set; }
    public bool HasClaim { get; set; }
    public bool IsNegotiableInstrument { get; set; }
    public bool IsValidated { get; set; }
    public string? ValidatedAt { get; set; }
    public string CreatedAt { get; set; } = string.Empty;
    public List<FactusRelatedNote> CreditNotes { get; set; } = [];
    public List<FactusRelatedNote> DebitNotes { get; set; } = [];
}