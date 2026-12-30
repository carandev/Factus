using System.Text.Json.Serialization;
using Factus.SDK.Utils;

namespace Factus.SDK.Models.NumberingRanges;

/// <summary>
/// Un rango de numeración reportado por la DIAN como asociado al software del usuario.
/// Shape más delgado que <see cref="FactusNumberingRangeResponse"/>: sin id/document/current/is_active.
/// </summary>
public sealed class FactusSoftwareNumberingRange
{
    public string Prefix { get; set; } = string.Empty;

    public int? From { get; set; }

    public int? To { get; set; }

    public string? ResolutionNumber { get; set; }

    public string? StartDate { get; set; }

    public string? EndDate { get; set; }

    public string? TechnicalKey { get; set; }
}

/// <summary>
/// Respuesta del API al listar los rangos de numeración asociados al software.
/// Shape de la envoltura no confirmada contra un response real (solo se documentan los campos,
/// no un JSON de ejemplo completo) — se asume el mismo patrón {"data": [...]} que el resto de
/// listados de este módulo.
/// </summary>
public sealed class FactusSoftwareNumberingRangeListResponse
{
    public List<FactusSoftwareNumberingRange> Data { get; set; } = [];
}
