
namespace Factus.SDK.Models.NumberingRanges;

/// <summary>
/// Respuesta del API para un rango de numeración de nómina electrónica.
/// Shape más simple que el de facturación: sin from/to/start_date/end_date/technical_key.
/// </summary>
public sealed class FactusPayrollNumberingRangeData
{
    /// <summary>
    /// La documentación muestra el id como número para nómina (a diferencia del id string
    /// documentado para facturación) — se acepta cualquiera de las dos formas.
    /// </summary>
    public string? Id { get; set; }

    public string Document { get; set; } = string.Empty;

    public string? DocumentName { get; set; }

    public string Prefix { get; set; } = string.Empty;

    /// <summary>
    /// No confirmado contra un ejemplo de response de listado (la página de listar nómina
    /// menciona este campo pero crear-rango no lo incluye) — queda nullable.
    /// </summary>
    public string? ResolutionNumber { get; set; }

    public string? Current { get; set; }

    public bool IsActive { get; set; }

    public string? DeletedAt { get; set; }

    public string? CreatedAt { get; set; }

    public string? UpdatedAt { get; set; }
}

/// <summary>Respuesta con un rango de nómina.</summary>
public sealed class FactusPayrollNumberingRangeResponse
{
    public string Status { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public FactusPayrollNumberingRangeData? Data { get; set; }
}
