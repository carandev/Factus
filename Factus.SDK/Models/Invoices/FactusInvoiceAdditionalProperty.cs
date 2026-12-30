
namespace Factus.SDK.Models.Invoices;

/// <summary>
/// Propiedad adicional devuelta por Factus para un item de factura.
/// </summary>
public sealed class FactusInvoiceAdditionalProperty
{
    /// <summary>
    /// Código de la propiedad. En transporte: <c>01</c>, <c>02</c> o <c>03</c>.
    /// </summary>
    public string? Code { get; set; }

    /// <summary>
    /// Nombre o descripción de la propiedad.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Valor enviado en la petición.
    /// </summary>
    public string? Value { get; set; }

    /// <summary>
    /// Cantidad asociada. Factus la devuelve como número JSON.
    /// </summary>
    public string? Quantity { get; set; }

    /// <summary>
    /// Unidad de medida de la cantidad. Ejemplo: <c>KGM</c>.
    /// </summary>
    public FactusCodeName? UnitMeasure { get; set; }
}
