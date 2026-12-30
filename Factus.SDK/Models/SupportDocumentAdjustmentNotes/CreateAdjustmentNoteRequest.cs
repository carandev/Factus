using Factus.SDK.Models.Invoices;
using Factus.SDK.Models.SupportDocuments;

namespace Factus.SDK.Models.SupportDocumentAdjustmentNotes;

/// <summary>
/// Request para crear y validar una nota de ajuste a un documento soporte.
/// Endpoint: POST /v2/adjustment-notes/validate
/// Corrige un documento soporte previamente emitido, igual que una nota crédito/débito corrige una factura.
/// </summary>
public sealed class CreateAdjustmentNoteRequest
{
    /// <summary>
    /// Código único de referencia de la nota de ajuste. Debe ser único en el sistema.
    /// </summary>
    public string ReferenceCode { get; set; } = string.Empty;

    /// <summary>
    /// Número del documento soporte que se corrige.
    /// </summary>
    public string SupportDocumentNumber { get; set; } = string.Empty;

    /// <summary>
    /// Código del motivo de la nota de ajuste.
    /// Ver tabla de referencia "motivos para la generación de notas de ajuste".
    /// </summary>
    public string CorrectionConceptCode { get; set; } = string.Empty;

    /// <summary>
    /// Hora de creación del documento. Formato: HH:mm:ss.
    /// </summary>
    public string? CreatedTime { get; set; }

    /// <summary>
    /// ID del rango de numeración. Requerido si hay más de un rango activo.
    /// </summary>
    public int? NumberingRangeId { get; set; }

    /// <summary>
    /// Observación de la nota de ajuste.
    /// </summary>
    public string? Observation { get; set; }

    /// <summary>
    /// Ajuste por redondeo de efectivo.
    /// </summary>
    public string? CashRoundingAmount { get; set; }

    /// <summary>
    /// Detalles de pago. Al menos uno es requerido.
    /// </summary>
    public List<CreateInvoicePaymentDetail> PaymentDetails { get; set; } = [];

    /// <summary>
    /// Información del proveedor (vendedor). Requerido — mismo shape que en el documento soporte original.
    /// </summary>
    public CreateSupportDocumentProvider Provider { get; set; } = new();

    /// <summary>
    /// Items (productos o servicios). Al menos uno es requerido.
    /// </summary>
    public List<CreateInvoiceItem> Items { get; set; } = [];
}
