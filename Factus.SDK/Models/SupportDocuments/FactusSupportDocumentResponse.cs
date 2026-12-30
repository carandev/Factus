using Factus.SDK.Models.Invoices;

namespace Factus.SDK.Models.SupportDocuments;

public sealed class FactusSupportDocumentResponse
{
    public string Status { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public FactusSupportDocumentData Data { get; set; } = new();
}

/// <summary>
/// Datos del documento soporte en la respuesta del API.
/// Shape modelado por analogía estructural con <see cref="FactusInvoiceData"/>/<see cref="CreditNotes.FactusCreditNoteData"/>
/// y los campos de request confirmados en la documentación oficial. Factus no publica un ejemplo de response
/// para documentos soporte en ninguna fuente accesible (mismo vacío documental de los demás módulos)
/// — tratar como riesgo conocido, no como contrato verificado field-by-field.
/// </summary>
public sealed class FactusSupportDocumentData
{
    /// <summary>
    /// Código único del documento ante la DIAN.
    /// </summary>
    public string Cuds { get; set; } = string.Empty;

    public List<FactusWithholdingTax> WithholdingTaxes { get; set; } = [];

    /// <summary>
    /// Notas de ajuste hechas a este documento.
    /// </summary>
    public FactusSupportDocumentRelatedNotes RelatedNotes { get; set; } = new();

    /// <summary>
    /// Enlace de consulta en la DIAN.
    /// </summary>
    public FactusLinks Links { get; set; } = new();

    public string ReferenceCode { get; set; } = string.Empty;
    public string Number { get; set; } = string.Empty;

    public List<FactusPaymentDetail> PaymentDetails { get; set; } = [];

    public bool IsValidated { get; set; }
    public string? ValidatedAt { get; set; }
    public Dictionary<string, string>? Errors { get; set; }
    public string? Observation { get; set; }
    public string? CreatedAt { get; set; }

    public FactusNumberingRange NumberingRange { get; set; } = new();

    public FactusCompany Company { get; set; } = new();
    public FactusSupportDocumentProvider Provider { get; set; } = new();

    public List<FactusInvoiceItem> Items { get; set; } = [];
    public List<FactusTax> Taxes { get; set; } = [];

    public FactusTotals Totals { get; set; } = new();
}

/// <summary>
/// Proveedor (vendedor) en la respuesta del API — contraparte de <see cref="CreateSupportDocumentProvider"/>.
/// Shape no confirmado por Factus (ver nota en <see cref="FactusSupportDocumentData"/>).
/// </summary>
public sealed class FactusSupportDocumentProvider
{
    public string? Dv { get; set; }

    /// <summary>
    /// Nombre que aparece en la representación gráfica.
    /// </summary>
    public string? GraphicRepresentationName { get; set; }

    public string? TradeName { get; set; }

    public FactusCodeName? Tribute { get; set; }

    public FactusCodeName? Country { get; set; }

    public FactusCodeName IdentificationDocument { get; set; } = new();
    public string Identification { get; set; } = string.Empty;
    public FactusCodeName LegalOrganization { get; set; } = new();
    public string? Names { get; set; }
    public string? Address { get; set; }
    public string? Company { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public FactusMunicipality? Municipality { get; set; }
}

public sealed class FactusSupportDocumentRelatedNotes
{
    public List<FactusRelatedNote> AdjustmentNotes { get; set; } = [];
}
