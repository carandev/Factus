using Factus.SDK.Models.CreditNotes;
using Factus.SDK.Models.Invoices;

namespace Factus.SDK.Models.DebitNotes;

/// <summary>
/// Request para crear y validar una nota débito.
/// Endpoint: POST /v2/debit-notes/validate
/// </summary>
public sealed class CreateDebitNoteRequest
{
    /// <summary>
    /// Código único de referencia de la nota débito. Debe ser único en el sistema.
    /// </summary>
    public string ReferenceCode { get; set; } = string.Empty;

    /// <summary>
    /// Código del concepto de corrección. Ver tabla de referencia "Códigos de corrección".
    /// </summary>
    public string CorrectionConceptCode { get; set; } = string.Empty;

    /// <summary>
    /// Código de operación de la nota débito. Default: "30".
    /// </summary>
    public string CustomizationId { get; set; } = "30";

    /// <summary>
    /// Número de la factura a la que se le generará la nota débito.
    /// No requerido cuando <see cref="CustomizationId"/> es "32".
    /// </summary>
    public string? BillNumber { get; set; }

    /// <summary>
    /// ID del rango de numeración. Requerido si hay más de un rango activo.
    /// </summary>
    public int? NumberingRangeId { get; set; }

    /// <summary>
    /// Indica si se envía correo electrónico al cliente. Default: true.
    /// </summary>
    public bool SendEmail { get; set; } = true;

    /// <summary>
    /// Fecha/hora de creación.
    /// </summary>
    public string? CreatedTime { get; set; }

    /// <summary>
    /// Observación de la nota débito. Máximo 500 caracteres.
    /// </summary>
    public string? Observation { get; set; }

    /// <summary>
    /// Detalles de pago. Al menos uno es requerido.
    /// </summary>
    public List<CreateInvoicePaymentDetail> PaymentDetails { get; set; } = [];

    /// <summary>
    /// Ajuste por redondeo de efectivo. Máximo ±500.00.
    /// </summary>
    public string? CashRoundingAmount { get; set; }

    /// <summary>
    /// Información del cliente. Condicional según el tipo de nota.
    /// </summary>
    public CreateInvoiceCustomer? Customer { get; set; }

    /// <summary>
    /// Items (productos o servicios). Al menos uno es requerido.
    /// </summary>
    public List<CreateInvoiceItem> Items { get; set; } = [];

    /// <summary>
    /// Información del establecimiento. Si se envía, todos sus campos son obligatorios.
    /// </summary>
    public CreateInvoiceEstablishment? Establishment { get; set; }

    /// <summary>
    /// Período de facturación. Requerido cuando <see cref="CustomizationId"/> es "32".
    /// </summary>
    public CreateInvoiceBillingPeriod? BillingPeriod { get; set; }

    /// <summary>
    /// Descuentos o recargos a nivel de nota débito.
    /// </summary>
    public List<CreateInvoiceAllowanceCharge>? AllowanceCharges { get; set; }

    /// <summary>
    /// Moneda extranjera para representación de valores.
    /// Reutiliza <see cref="CreateCreditNoteCurrency"/> (mismo shape, confirmado contra la colección oficial).
    /// </summary>
    public CreateCreditNoteCurrency? Currency { get; set; }

    /// <summary>
    /// Datos del sector salud. Si se envía, todos sus campos internos son obligatorios.
    /// </summary>
    public FactusHealth? Health { get; set; }
}
