using Factus.SDK.Models.Invoices;

namespace Factus.SDK.Models.CreditNotes;

/// <summary>
/// Request para crear y validar una nota crédito.
/// Endpoint: POST /v2/credit-notes/validate
/// </summary>
/// <remarks>
/// A diferencia de facturas y notas débito, la documentación oficial de este endpoint no incluye
/// <c>send_email</c>. Use <c>IFactusCreditNoteClient.SendEmailAsync</c> para enviar el correo.
/// </remarks>
public sealed class CreateCreditNoteRequest
{
    /// <summary>
    /// Código único de referencia de la nota crédito. Debe ser único en el sistema.
    /// </summary>
    public string ReferenceCode { get; set; } = string.Empty;

    /// <summary>
    /// Código del concepto de corrección. Ver tabla de referencia "Códigos de corrección".
    /// </summary>
    public string CorrectionConceptCode { get; set; } = string.Empty;

    /// <summary>
    /// Código de operación de la nota crédito. Default: "20".
    /// </summary>
    public string CustomizationId { get; set; } = "20";

    /// <summary>
    /// Número de la factura a la que se le generará la nota crédito.
    /// No requerido cuando <see cref="CustomizationId"/> es "22".
    /// </summary>
    public string? BillNumber { get; set; }

    /// <summary>
    /// ID del rango de numeración. Requerido si hay más de un rango activo.
    /// </summary>
    public int? NumberingRangeId { get; set; }

    /// <summary>
    /// Moneda extranjera para representación de valores.
    /// </summary>
    public CreateCreditNoteCurrency? Currency { get; set; }

    /// <summary>
    /// Observación de la nota crédito. Máximo 500 caracteres.
    /// </summary>
    public string? Observation { get; set; }

    /// <summary>
    /// Detalles de pago. Al menos uno es requerido.
    /// </summary>
    public List<CreateInvoicePaymentDetail> PaymentDetails { get; set; } = [];

    /// <summary>
    /// Ajuste por redondeo de efectivo.
    /// </summary>
    public string? CashRoundingAmount { get; set; }

    /// <summary>
    /// Datos del sector salud. Si se envía, todos sus campos internos son obligatorios.
    /// </summary>
    public FactusHealth? Health { get; set; }

    /// <summary>
    /// Información del establecimiento. Si se envía, todos sus campos son obligatorios.
    /// </summary>
    public CreateInvoiceEstablishment? Establishment { get; set; }

    /// <summary>
    /// Período de facturación. Requerido cuando <see cref="CustomizationId"/> es "22".
    /// </summary>
    public CreateInvoiceBillingPeriod? BillingPeriod { get; set; }

    /// <summary>
    /// Información del cliente. Si se omite, se usan los datos de la factura original.
    /// </summary>
    public CreateInvoiceCustomer? Customer { get; set; }

    /// <summary>
    /// Items (productos o servicios). Al menos uno es requerido.
    /// </summary>
    public List<CreateInvoiceItem> Items { get; set; } = [];

    /// <summary>
    /// Descuentos o recargos a nivel de nota crédito.
    /// </summary>
    public List<CreateInvoiceAllowanceCharge>? AllowanceCharges { get; set; }
}

/// <summary>
/// Moneda extranjera para CreateCreditNoteRequest.
/// Shape confirmado contra la colección oficial de Postman de Factus (ejemplo "Con doble moneda" de facturas,
/// mismo objeto reutilizado por notas crédito).
/// </summary>
public sealed class CreateCreditNoteCurrency
{
    /// <summary>
    /// Código ISO de la moneda extranjera. Ej: "USD".
    /// </summary>
    public string Type { get; set; } = string.Empty;

    /// <summary>
    /// Tasa de cambio (TRM) aplicada.
    /// </summary>
    public string ExchangeRate { get; set; } = string.Empty;

    /// <summary>
    /// Fecha en la que se fijó la tasa de cambio (YYYY-MM-DD).
    /// </summary>
    public string? ExchangeRateDate { get; set; }
}
