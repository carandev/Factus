using System.Text.Json;

namespace Factus.SDK.Models.Invoices;

public sealed class FactusInvoiceData
{
    /// <summary>
    /// Moneda extranjera, si se indicó una.
    /// </summary>
    public JsonElement? Currency { get; set; }

    public string ReferenceCode { get; set; } = string.Empty;
    public string Number { get; set; } = string.Empty;
    public FactusCodeName DocumentType { get; set; } = new();
    public FactusCodeName OperationType { get; set; } = new();

    public JsonElement? OrderReference { get; set; }
    public FactusInvoiceBillingPeriod? BillingPeriod { get; set; }

    public List<FactusPaymentDetail> PaymentDetails { get; set; } = [];

    public bool SendEmail { get; set; }
    public bool HasClaim { get; set; }
    public bool IsNegotiableInstrument { get; set; }
    public bool IsValidated { get; set; }

    public string? ValidatedAt { get; set; }
    public Dictionary<string, string>? Errors { get; set; }
    public string? Observation { get; set; }
    public string? CreatedAt { get; set; }

    public FactusNumberingRange NumberingRange { get; set; } = new();

    public FactusInvoiceHealth? Health { get; set; }
    public FactusInvoiceBeneficiary? Beneficiary { get; set; }

    public FactusCompany Company { get; set; } = new();
    public FactusCustomer Customer { get; set; } = new();

    public List<FactusInvoiceItem> Items { get; set; } = [];
    public List<object> PrepaymentDetails { get; set; } = [];
    public List<object> AllowanceCharges { get; set; } = [];
    public List<FactusTax> Taxes { get; set; } = [];
    public List<FactusWithholdingTax> WithholdingTaxes { get; set; } = [];

    public FactusTotals Totals { get; set; } = new();

    public List<object> RelatedDocuments { get; set; } = [];
    public FactusRelatedNotes RelatedNotes { get; set; } = new();

    public string Cufe { get; set; } = string.Empty;
    public FactusLinks Links { get; set; } = new();
}