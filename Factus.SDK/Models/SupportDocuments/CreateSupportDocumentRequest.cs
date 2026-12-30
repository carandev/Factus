using Factus.SDK.Models.Invoices;

namespace Factus.SDK.Models.SupportDocuments;

/// <summary>
/// Request para crear y validar un documento soporte.
/// Endpoint: POST /v2/support-documents/validate
/// Un documento soporte lo emite el COMPRADOR cuando adquiere bienes/servicios de un
/// proveedor no obligado a facturar electrónicamente — por eso no tiene "Customer" sino
/// "Provider" (el vendedor/proveedor, no el comprador).
/// </summary>
public sealed class CreateSupportDocumentRequest
{
    /// <summary>
    /// Código único de referencia del documento soporte. Debe ser único en el sistema.
    /// </summary>
    public string ReferenceCode { get; set; } = string.Empty;

    /// <summary>
    /// ID del rango de numeración. Requerido si hay más de un rango activo.
    /// </summary>
    public int? NumberingRangeId { get; set; }

    /// <summary>
    /// Hora de creación del documento. Formato: HH:mm:ss.
    /// </summary>
    public string? CreatedTime { get; set; }

    /// <summary>
    /// Observación del documento soporte. Máximo 500 caracteres.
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
    /// Información del establecimiento. Si se envía, todos sus campos son obligatorios.
    /// </summary>
    public CreateInvoiceEstablishment? Establishment { get; set; }

    /// <summary>
    /// Información del proveedor (vendedor del que se adquiere el bien/servicio). Requerido.
    /// </summary>
    public CreateSupportDocumentProvider Provider { get; set; } = new();

    /// <summary>
    /// Items (productos o servicios). Al menos uno es requerido.
    /// </summary>
    public List<CreateInvoiceItem> Items { get; set; } = [];
}

/// <summary>
/// Información del proveedor (vendedor) para CreateSupportDocumentRequest.
/// Campo confirmado contra la documentación oficial de Factus — distinto de
/// <see cref="CreateInvoiceCustomer"/> (no tiene tribute_code/trade_name, sí tiene country_code).
/// </summary>
public sealed class CreateSupportDocumentProvider
{
    /// <summary>
    /// Código del tipo de documento de identificación. Default: "31" (NIT).
    /// </summary>
    public string IdentificationDocumentCode { get; set; } = "31";

    /// <summary>
    /// Número de identificación del proveedor.
    /// </summary>
    public string Identification { get; set; } = string.Empty;

    /// <summary>
    /// Código del tipo de organización legal.
    /// "1" = Persona jurídica (requiere Company). "2" = Persona natural (requiere Names).
    /// </summary>
    public string LegalOrganizationCode { get; set; } = "1";

    /// <summary>
    /// Nombres del proveedor. Obligatorio si LegalOrganizationCode = "2".
    /// </summary>
    public string? Names { get; set; }

    /// <summary>
    /// Dirección del proveedor.
    /// </summary>
    public string? Address { get; set; }

    /// <summary>
    /// Código de país. Default: "CO" (Colombia).
    /// </summary>
    public string CountryCode { get; set; } = "CO";

    /// <summary>
    /// Razón social. Obligatorio si LegalOrganizationCode = "1".
    /// </summary>
    public string? Company { get; set; }

    /// <summary>
    /// Correo electrónico del proveedor.
    /// </summary>
    public string? Email { get; set; }

    /// <summary>
    /// Número de teléfono del proveedor.
    /// </summary>
    public string? Phone { get; set; }

    /// <summary>
    /// Código del municipio de Colombia. Solo para proveedores colombianos.
    /// </summary>
    public string? MunicipalityCode { get; set; }

    /// <summary>
    /// Dígito de verificación. Si se omite, Factus lo calcula.
    /// </summary>
    public string? Dv { get; set; }

    /// <summary>
    /// Nombre comercial del proveedor.
    /// </summary>
    public string? TradeName { get; set; }
}
