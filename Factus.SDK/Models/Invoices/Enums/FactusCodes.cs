namespace Factus.SDK.Models.Invoices.Enums;

/// <summary>
/// Códigos de métodos de pago según la API Factus.
/// </summary>
public enum FactusPaymentMethodCode
{
    /// <summary>
    /// Efectivo.
    /// </summary>
    Efectivo = 10,

    /// <summary>
    /// Transferencia.
    /// </summary>
    Transferencia = 47,

    /// <summary>
    /// Cheque.
    /// </summary>
    Cheque = 20,

    /// <summary>
    /// Tarjeta de crédito.
    /// </summary>
    TarjetaCredito = 48,

    /// <summary>
    /// Tarjeta de débito.
    /// </summary>
    TarjetaDebito = 49,

    /// <summary>
    /// Consignación.
    /// </summary>
    Consignacion = 42
}

/// <summary>
/// Códigos de unidades de medida según la API Factus.
/// </summary>
public enum UnitMeasureCode
{
    /// <summary>
    /// Unidad.
    /// </summary>
    Unidad = 94,

    /// <summary>
    /// Kilogramo.
    /// </summary>
    Kilogramo = 414,

    /// <summary>
    /// Galón.
    /// </summary>
    Galon = 874,

    /// <summary>
    /// Litro.
    /// </summary>
    Litro = 350,

    /// <summary>
    /// Hora.
    /// </summary>
    Hora = 884
}

/// <summary>
/// Códigos de estándar de identificación de producto.
/// </summary>
public enum ProductStandardCode
{
    /// <summary>
    /// Estándar de adopción del contribuyente (GTIN).
    /// </summary>
    GTIN = 1,

    /// <summary>
    /// Código propio del contribuyente.
    /// </summary>
    Proveedor = 13,

    /// <summary>
    /// Estándar internacional.
    /// </summary>
    International = 1,

    /// <summary>
    /// Sin código - adopción del contribuyente.
    /// </summary>
    SinCodigo = 999
}

/// <summary>
/// Códigos de impuestos según la API Factus.
/// </summary>
public enum FactusTaxCode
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
    /// Impuesto de industria y comercio (ICA).
    /// </summary>
    ICA = 03,

    /// <summary>
    /// Retención en la fuente.
    /// </summary>
    Rtf = 06
}