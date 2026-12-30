using Factus.SDK.Validation;

namespace Factus.SDK.Models.Invoices;

/// <summary>
/// Request para crear y validar una factura electrónica.
/// Endpoint: POST /v2/bills/validate
/// </summary>
public class CreateInvoiceRequest
{
    /// <summary>
    /// Código único de referencia de la factura. Debe ser único en el sistema.
    /// </summary>
    public string ReferenceCode { get; set; } = string.Empty;

    /// <summary>
    /// Código del tipo de documento. Default: "01" (Factura electrónica de venta).
    /// Ver: <see cref="Enums.DocumentTypeCode"/>
    /// </summary>
    public string Document { get; set; } = "01";

    /// <summary>
    /// ID del rango de numeración. Opcional si solo tienes un rango activo.
    /// </summary>
    public int? NumberingRangeId { get; set; }

    /// <summary>
    /// Código del tipo de operación. Default: "10" (Estándar).
    /// Ver: <see cref="Enums.OperationType"/>
    /// </summary>
    public string OperationType { get; set; } = "10";

    /// <summary>
    /// Indica si se envía correo electrónico al cliente. Default: true.
    /// </summary>
    public bool SendEmail { get; set; } = true;

    /// <summary>
    /// Observación de la factura. Máximo 500 caracteres.
    /// </summary>
    public string? Observation { get; set; }

    /// <summary>
    /// Detalles de pago. Al menos uno es requerido.
    /// </summary>
    public List<CreateInvoicePaymentDetail> PaymentDetails { get; set; } = [];

    /// <summary>
    /// Ajuste por redondeo de efectivo. Valor máximo: ±500.00.
    /// </summary>
    public string? CashRoundingAmount { get; set; }

    /// <summary>
    /// Información del establecimiento. Si se envía, todos sus campos son obligatorios.
    /// </summary>
    public CreateInvoiceEstablishment? Establishment { get; set; }

    /// <summary>
    /// Período de facturación. Si se envía, todos sus campos son obligatorios.
    /// </summary>
    public CreateInvoiceBillingPeriod? BillingPeriod { get; set; }

    /// <summary>
    /// Referencia de la orden de pedido.
    /// </summary>
    public CreateInvoiceOrderReference? OrderReference { get; set; }

    /// <summary>
    /// Documentos relacionados. Obligatorio cuando document = "03".
    /// </summary>
    public List<CreateInvoiceRelatedDocument>? RelatedDocuments { get; set; }

    /// <summary>
    /// Información del cliente. Todos los campos obligatorios deben estar completos.
    /// </summary>
    public CreateInvoiceCustomer Customer { get; set; } = new();

    /// <summary>
    /// Items (productos o servicios). Al menos uno es requerido.
    /// </summary>
    public List<CreateInvoiceItem> Items { get; set; } = [];

    /// <summary>
    /// Descuentos o recargos a nivel de factura.
    /// </summary>
    public List<CreateInvoiceAllowanceCharge>? AllowanceCharges { get; set; }

    /// <summary>
    /// Detalles de anticipos. Requerido por el API sandbox.
    /// </summary>
    public List<CreateInvoicePrepaymentDetail>? PrepaymentDetails { get; set; }

    /// <summary>
    /// Datos del beneficiario (paciente) para facturas del sector salud.
    /// Obligatorio para SS-Recaudo cuando se envía.
    /// </summary>
    public FactusBeneficiary? Beneficiary { get; set; }

    /// <summary>
    /// Datos del sector salud.
    /// Obligatorio para SS-CUFE, SS-Reporte y SS-SinAporte.
    /// Si se envía, todos sus campos internos son obligatorios.
    /// </summary>
    public FactusHealth? Health { get; set; }

    /// <summary>
    /// Valida esta solicitud contra las reglas condicionalmente obligatorias de DIAN.
    /// Llamada opcional: <see cref="Factus.SDK.Clients.FactusInvoiceClient.CreateInvoiceAsync"/> no la invoca
    /// automáticamente y su comportamiento no cambia si el llamador no valida.
    /// </summary>
    /// <returns>Un <see cref="FactusValidationResult"/> con todas las violaciones encontradas.</returns>
    public FactusValidationResult Validate() => CreateInvoiceRequestValidator.Validate(this);

    /// <summary>
    /// Hora de creación del documento (HH:mm:ss).
    /// </summary>
    public string? CreatedTime { get; set; }

    /// <summary>
    /// Moneda extranjera para mostrar los totales en la representación gráfica.
    /// </summary>
    public CreditNotes.CreateCreditNoteCurrency? Currency { get; set; }
}

/// <summary>
/// Datos del beneficiario (paciente) para facturas del sector salud.
/// </summary>
public sealed class FactusBeneficiary
{
    /// <summary>
    /// Código del tipo de documento del paciente.
    /// </summary>
    public string IdentificationDocumentCode { get; set; } = string.Empty;

    /// <summary>
    /// Número de identificación del paciente.
    /// Obligatorio salvo que IdentificationDocumentCode sea "SI", "MS" o "AS".
    /// </summary>
    public string? IdentificationNumber { get; set; }

    /// <summary>
    /// Nombres del paciente.
    /// </summary>
    public string? Names { get; set; }

    /// <summary>
    /// Apellidos del paciente.
    /// </summary>
    public string? Surnames { get; set; }
}

/// <summary>
/// Datos del sector salud para facturas de salud.
/// </summary>
public sealed class FactusHealth
{
    /// <summary>
    /// Código del prestador de servicios de salud (IPS/EPS).
    /// </summary>
    public string ProviderCode { get; set; } = string.Empty;

    /// <summary>
    /// Código del método de pago en salud.
    /// </summary>
    public string PaymentMethodCode { get; set; } = string.Empty;

    /// <summary>
    /// Código del plan de cobertura en salud.
    /// </summary>
    public string CoverageCode { get; set; } = string.Empty;

    /// <summary>
    /// Número del contrato con la entidad pagadora.
    /// </summary>
    public string? ContractNumber { get; set; }

    /// <summary>
    /// Número de póliza. Requerido cuando el plan de cobertura corresponde a una póliza (SOAT, ARL, etc.).
    /// </summary>
    public string? PolicyNumber { get; set; }

    /// <summary>
    /// Código de la causal por la que se factura sin contrato. Obligatorio cuando no se envía
    /// <see cref="ContractNumber"/>.
    /// </summary>
    public string? WithoutContractCode { get; set; }
}