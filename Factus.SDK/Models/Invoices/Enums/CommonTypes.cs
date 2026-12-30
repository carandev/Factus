namespace Factus.SDK.Models.Invoices.Enums;

/// <summary>
/// Códigos de tipos de organización legal.
/// </summary>
public enum LegalOrganizationType
{
    /// <summary>
    /// Persona jurídica.
    /// </summary>
    Juridica = 1,

    /// <summary>
    /// Persona natural.
    /// </summary>
    Natural = 2
}

/// <summary>
/// Códigos de formas de pago.
/// </summary>
public enum PaymentForm
{
    /// <summary>
    /// Pago de contado.
    /// </summary>
    Contado = 1,

    /// <summary>
    /// Pago a crédito.
    /// </summary>
    Credito = 2
}

/// <summary>
/// Códigos de métodos de pago.
/// </summary>
public enum PaymentMethod
{
    /// <summary>
    /// Efectivo.
    /// </summary>
    Efectivo = 10,

    /// <summary>
    /// Crédito.
    /// </summary>
    Credito = 11,

    /// <summary>
    /// Tarjeta crédito.
    /// </summary>
    TarjetaCredito = 12,

    /// <summary>
    /// Tarjeta débito.
    /// </summary>
    TarjetaDebito = 13,

    /// <summary>
    /// Transferencia.
    /// </summary>
    Transferencia = 14,

    /// <summary>
    /// Cheque.
    /// </summary>
    Cheque = 15,

    /// <summary>
    /// Vale.
    /// </summary>
    Vale = 16
}

/// <summary>
/// Códigos de tipos de documentos para la factura.
/// </summary>
public enum DocumentTypeCode
{
    /// <summary>
    /// Factura electrónico de venta.
    /// </summary>
    FacturaElectronicaVenta = 01,

    /// <summary>
    /// Factura electronica de venta exportacion.
    /// </summary>
    FacturaExportacion = 02,

    /// <summary>
    /// Factura electronica de venta cuenta por pagar.
    /// </summary>
    FacturaCuentaPorPagar = 03
}

/// <summary>
/// Códigos de tipos de operación.
/// </summary>
public enum OperationType
{
    /// <summary>
    /// Estándar.
    /// </summary>
    Estandar = 10,

    /// <summary>
    /// Mandatos.
    /// </summary>
    Mandatos = 11,

    /// <summary>
    /// Transporte.
    /// </summary>
    Transporte = 12
}

/// <summary>
/// Códigos de tributos/impuestos.
/// </summary>
public enum TaxCode
{
    /// <summary>
    /// Impuesto al valor agregado (IVA).
    /// </summary>
    IVA = 01,

    /// <summary>
    /// Impuesto al consumo.
    /// </summary>
    IC = 04,

    /// <summary>
    /// Impuesto de industria y comercio.
    /// </summary>
    Ica = 03,

    /// <summary>
    /// Retencion en la fuente.
    /// </summary>
    Rtf = 06
}

/// <summary>
/// Códigos de tributo para clientes.
/// </summary>
public enum TributeCode
{
    /// <summary>
    /// No aplica.
    /// </summary>
    ZZ = 0,

    /// <summary>
    /// Responsable de IVA.
    /// </summary>
    R = 1,

    /// <summary>
    /// No responsable de IVA.
    /// </summary>
    Z = 2
}