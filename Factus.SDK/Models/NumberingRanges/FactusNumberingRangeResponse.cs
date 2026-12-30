
namespace Factus.SDK.Models.NumberingRanges;

/// <summary>
/// Respuesta del API para un rango de numeración de facturación.
/// A diferencia de facturas/notas crédito/débito, este endpoint retorna el objeto
/// directamente (sin envolver en status/message/data).
/// </summary>
public sealed class FactusNumberingRangeData
{
    /// <summary>
    /// ID del rango. El listado lo devuelve como número.
    /// </summary>
    public string Id { get; set; } = string.Empty;

    public string Document { get; set; } = string.Empty;

    public string? DocumentName { get; set; }

    public string Prefix { get; set; } = string.Empty;

    public int? From { get; set; }

    public int? To { get; set; }

    /// <summary>
    /// La documentación de Factus es inconsistente: unas páginas muestran "current" como string,
    /// otras como número. Se acepta cualquiera de las dos formas.
    /// </summary>
    public string? Current { get; set; }

    public string? ResolutionNumber { get; set; }

    public string? StartDate { get; set; }

    public string? EndDate { get; set; }

    public string? TechnicalKey { get; set; }

    /// <summary>
    /// La documentación de Factus es inconsistente: unas páginas muestran 0/1, otras true/false.
    /// Se acepta cualquiera de las dos formas.
    /// </summary>
    public bool IsExpired { get; set; }

    public bool IsActive { get; set; }

    /// <summary>
    /// Indica si el rango pertenece a otro sistema.
    /// </summary>
    public bool? IsExternal { get; set; }

    /// <summary>
    /// Fecha de eliminación. Es null si el rango no se ha eliminado.
    /// </summary>
    public string? DeletedAt { get; set; }

    public string? CreatedAt { get; set; }

    public string? UpdatedAt { get; set; }
}

/// <summary>Respuesta con un rango de facturación.</summary>
public sealed class FactusNumberingRangeResponse
{
    public string Status { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public FactusNumberingRangeData? Data { get; set; }
}
