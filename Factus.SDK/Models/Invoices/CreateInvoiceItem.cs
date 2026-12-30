using System.Text.Json.Serialization;
using Factus.SDK.Utils;

namespace Factus.SDK.Models.Invoices;

/// <summary>
/// Item (producto o servicio) para CreateInvoiceRequest.
/// Representa una línea de producto o servicio en la factura.
/// </summary>
public sealed class CreateInvoiceItem
{
    /// <summary>
    /// Indica el tipo de ingreso. Requerido para operation_type 11, 12 o SS-Recaudo.
    /// "0" = Ingreso propio, "1" = Ingresos recibidos para terceros.
    /// </summary>
    public string? SchemeId { get; set; }

    /// <summary>
    /// Código del concepto de recaudo. Requerido para operation_type SS-Recaudo.
    /// "COP" = Copago, "CUO" = Cuota moderadora, "PAC" = Pagos compartidos en planes voluntarios de salud.
    /// </summary>
    public string? CollectionConceptCode { get; set; }

    /// <summary>
    /// Código de referencia del producto o servicio.
    /// </summary>
    public string CodeReference { get; set; } = string.Empty;

    /// <summary>
    /// Nombre o descripción del producto o servicio.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Cantidad del producto o servicio. Máximo dos decimales.
    /// </summary>
    public string Quantity { get; set; } = "1.00";

    /// <summary>
    /// Porcentaje de descuento aplicable al item. Máximo dos decimales. Alternativa a DiscountAmount.
    /// </summary>
    public string? DiscountRate { get; set; } = "0.00";

    /// <summary>
    /// Precio unitario sin impuestos ni descuentos. Máximo dos decimales.
    /// </summary>
    public string Price { get; set; } = string.Empty;

    /// <summary>
    /// Código de la unidad de medida. Default: "94" (unidad).
    /// Use GET /v2/unit-measures para obtener la lista completa.
    /// </summary>
    public string UnitMeasureCode { get; set; } = "94";

    /// <summary>
    /// Código estándar de identificación del producto.
    /// Use "999" para estándar de adopción del contribuyente.
    /// </summary>
    public string? StandardCode { get; set; }

    /// <summary>
    /// Lista de impuestos aplicados al item.
    /// </summary>
    public List<CreateInvoiceItemTax> Taxes { get; set; } = [];

    /// <summary>
    /// Lista de autorretenciones aplicadas al item.
    /// </summary>
    public List<CreateInvoiceItemWithholdingTax> WithholdingTaxes { get; set; } = [];

    /// <summary>
    /// Nota adicional sobre el producto o servicio.
    /// </summary>
    public string? Note { get; set; }

    /// <summary>
    /// Información del mandante. Requerido cuando scheme_id = "1" y operation_type = 11 o SS-Recaudo.
    /// </summary>
    public CreateInvoiceItemMandate? Mandate { get; set; }

    /// <summary>
    /// Propiedades adicionales para transporte de carga.
    /// Requerido cuando operation_type = 12 y scheme_id = "1".
    /// </summary>
    public List<CreateInvoiceItemAdditionalProperty>? AdditionalProperties { get; set; }

    /// <summary>
    /// Monto del descuento. Máximo dos decimales.
    /// </summary>
    public string? DiscountAmount { get; set; }

    /// <summary>
    /// Identificación del producto según el vendedor.
    /// </summary>
    public CreateInvoiceItemSellerIdentification? SellerIdentification { get; set; }

    /// <summary>
    /// Marcas del producto. Máximo 3, de 100 caracteres cada una.
    /// </summary>
    public List<string>? BrandNames { get; set; }

    /// <summary>
    /// Modelos del producto. Máximo 3, de 100 caracteres cada uno.
    /// </summary>
    public List<string>? ModelNames { get; set; }

    /// <summary>
    /// Información de la muestra comercial, cuando el item se entrega sin cobro.
    /// </summary>
    public CreateInvoiceItemCommercialSample? CommercialSample { get; set; }

    /// <summary>
    /// Fecha de adquisición. Solo aplica a documentos soporte.
    /// </summary>
    public CreateSupportDocumentItemPeriod? Period { get; set; }
}

/// <summary>
/// Información del mandante para items de facturas de mandatos.
/// </summary>
public sealed class CreateInvoiceItemMandate
{
    /// <summary>
    /// Código del tipo de documento de identificación del mandante.
    /// </summary>
    public string IdentificationDocumentCode { get; set; } = string.Empty;

    /// <summary>
    /// Número de identificación del mandante.
    /// </summary>
    public string Identification { get; set; } = string.Empty;
}

/// <summary>
/// Propiedad adicional para items de transporte de carga.
/// </summary>
[JsonConverter(typeof(TransportPropertyJsonConverter))]
public sealed class CreateInvoiceItemAdditionalProperty
{
    /// <summary>
    /// Código del tipo de operación de transporte.
    /// "01" = Consecutivo RNDC, "02" = Consecutivo interno, "03" = Valor del flete.
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// Valor de la característica. Cuando code = "03" debe ser un entero y se envía como número JSON.
    /// </summary>
    public string Value { get; set; } = string.Empty;

    /// <summary>
    /// Cantidad transportada, sin decimales. Obligatorio cuando code = "03"; se envía como número JSON.
    /// </summary>
    public string? Quantity { get; set; }

    /// <summary>
    /// Unidad de medida. Solo acepta "KGM" (kilogramos) o "GLL" (galones).
    /// Obligatorio cuando code = "03".
    /// </summary>
    public string? UnitMeasureCode { get; set; }

    /// <summary>
    /// Nombre de la característica (ej. "MatriculaInmobiliaria"). Alternativa a code para propiedades que no son de transporte.
    /// </summary>
    public string? Name { get; set; }
}

/// <summary>
/// Identificación del producto o servicio según el vendedor.
/// </summary>
public sealed class CreateInvoiceItemSellerIdentification
{
    /// <summary>
    /// Código del vendedor. Máximo 50 caracteres.
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// Código de una variante del producto (talla, color, presentación).
    /// </summary>
    public string? ExtendedCode { get; set; }
}

/// <summary>
/// Muestra comercial entregada sin cobro.
/// </summary>
public sealed class CreateInvoiceItemCommercialSample
{
    /// <summary>
    /// Base del precio de referencia: "01" valor comercial, "02" valor en inventarios, "03" otro valor.
    /// </summary>
    public string ReferencePriceType { get; set; } = string.Empty;

    /// <summary>
    /// Precio de referencia. Máximo dos decimales.
    /// </summary>
    public string ReferencePrice { get; set; } = string.Empty;
}

/// <summary>
/// Período de adquisición de un item de documento soporte.
/// </summary>
public sealed class CreateSupportDocumentItemPeriod
{
    /// <summary>
    /// Forma de generación: "1" por operación, "2" acumulado semanal.
    /// </summary>
    public string GenerationMode { get; set; } = string.Empty;

    /// <summary>
    /// Fecha de adquisición (YYYY-MM-DD). Requerida cuando generation_mode = "2".
    /// </summary>
    public string? StartDate { get; set; }
}
