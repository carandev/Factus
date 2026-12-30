using System.Text.Json;
using Factus.SDK.Models.Invoices;

namespace Factus.SDK.Models.DebitNotes;

public sealed class FactusDebitNoteResponse
{
    public string Status { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public FactusDebitNoteData Data { get; set; } = new();
}

/// <summary>
/// Datos de la nota débito en la respuesta del API.
/// Shape modelado por analogía estructural con <see cref="FactusInvoiceData"/>/FactusCreditNoteData (misma familia
/// DIAN) y los campos de request confirmados en la documentación oficial. Factus no publica un ejemplo de response
/// para notas débito en ninguna fuente accesible (mismo vacío documental ya encontrado con facturas y notas
/// crédito) — tratar como riesgo conocido, no como contrato verificado field-by-field.
/// </summary>
public sealed class FactusDebitNoteData
{
    /// <summary>
    /// Concepto de corrección.
    /// </summary>
    public FactusCodeName? CorrectionConcept { get; set; }

    /// <summary>
    /// Factura que corrige. Null en las notas sin referencia a una factura.
    /// </summary>
    public FactusBillReference? Bill { get; set; }

    /// <summary>
    /// Período de las facturas corregidas, en las notas sin referencia.
    /// </summary>
    public FactusInvoiceBillingPeriod? BillingPeriod { get; set; }

    public bool SendEmail { get; set; }

    /// <summary>
    /// Código único de la nota ante la DIAN.
    /// </summary>
    public string Cude { get; set; } = string.Empty;

    /// <summary>
    /// Descuentos o recargos a nivel de documento.
    /// </summary>
    public List<object> AllowanceCharges { get; set; } = [];

    public List<FactusWithholdingTax> WithholdingTaxes { get; set; } = [];

    /// <summary>
    /// Moneda extranjera, si se indicó una.
    /// </summary>
    public JsonElement? Currency { get; set; }

    public FactusInvoiceHealth? Health { get; set; }

    public string ReferenceCode { get; set; } = string.Empty;
    public string Number { get; set; } = string.Empty;
    public FactusCodeName CustomizationId { get; set; } = new();
    public List<FactusPaymentDetail> PaymentDetails { get; set; } = [];

    public bool IsValidated { get; set; }
    public string? ValidatedAt { get; set; }
    public Dictionary<string, string>? Errors { get; set; }
    public string? Observation { get; set; }
    public string? CreatedAt { get; set; }

    public FactusCompany Company { get; set; } = new();
    public FactusCustomer Customer { get; set; } = new();

    public List<FactusInvoiceItem> Items { get; set; } = [];
    public List<FactusTax> Taxes { get; set; } = [];

    public FactusTotals Totals { get; set; } = new();

    public FactusLinks Links { get; set; } = new();
}
