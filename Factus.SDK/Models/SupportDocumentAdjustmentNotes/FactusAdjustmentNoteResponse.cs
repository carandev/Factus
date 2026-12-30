using Factus.SDK.Models.Invoices;
using Factus.SDK.Models.SupportDocuments;

namespace Factus.SDK.Models.SupportDocumentAdjustmentNotes;

public sealed class FactusAdjustmentNoteResponse
{
    public string Status { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public FactusAdjustmentNoteData Data { get; set; } = new();
}

/// <summary>
/// Datos de la nota de ajuste en la respuesta del API.
/// Shape confirmado parcialmente contra el ejemplo oficial de "ver" (reference_code, number,
/// correction_concept, is_validated, validated_at, support_document, totals); el resto (payment_details,
/// provider, items) se modela por analogía con el request y con FactusSupportDocumentData — Factus no
/// publica un ejemplo de response completo. Mismo riesgo conocido de los demás módulos.
/// </summary>
public sealed class FactusAdjustmentNoteData
{
    /// <summary>
    /// Código único de la nota ante la DIAN.
    /// </summary>
    public string Cuds { get; set; } = string.Empty;

    public FactusCompany Company { get; set; } = new();

    public List<FactusTax> Taxes { get; set; } = [];

    public List<FactusWithholdingTax> WithholdingTaxes { get; set; } = [];

    /// <summary>
    /// Enlace de consulta en la DIAN.
    /// </summary>
    public FactusLinks Links { get; set; } = new();

    public string ReferenceCode { get; set; } = string.Empty;
    public string Number { get; set; } = string.Empty;

    public FactusCodeName CorrectionConcept { get; set; } = new();

    public bool IsValidated { get; set; }
    public string? ValidatedAt { get; set; }
    public Dictionary<string, string>? Errors { get; set; }
    public string? Observation { get; set; }
    public string? CreatedAt { get; set; }

    /// <summary>
    /// Referencia al documento soporte corregido — confirmado en la doc oficial (number + cuds).
    /// </summary>
    public FactusAdjustmentNoteSupportDocumentReference SupportDocument { get; set; } = new();

    public List<FactusPaymentDetail> PaymentDetails { get; set; } = [];
    public FactusSupportDocumentProvider Provider { get; set; } = new();
    public List<FactusInvoiceItem> Items { get; set; } = [];

    public FactusTotals Totals { get; set; } = new();
}

/// <summary>
/// Referencia al documento soporte original que una nota de ajuste corrige.
/// Shape confirmado contra el ejemplo oficial de "ver" (number + cuds).
/// </summary>
public sealed class FactusAdjustmentNoteSupportDocumentReference
{
    public string ReferenceCode { get; set; } = string.Empty;

    public string Number { get; set; } = string.Empty;
    public string Cuds { get; set; } = string.Empty;
}
