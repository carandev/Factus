namespace Factus.SDK.Models.NumberingRanges;

/// <summary>
/// Request para crear un rango de numeración de facturación.
/// Endpoint: POST /v2/numbering-ranges
/// </summary>
public sealed class CreateNumberingRangeRequest
{
    /// <summary>
    /// Código del tipo de documento (tabla de referencia).
    /// </summary>
    public string Document { get; set; } = string.Empty;

    /// <summary>
    /// Prefijo alfanumérico del rango. Máximo 4 caracteres.
    /// </summary>
    public string Prefix { get; set; } = string.Empty;

    /// <summary>
    /// Número de resolución de la DIAN.
    /// </summary>
    public string ResolutionNumber { get; set; } = string.Empty;

    /// <summary>
    /// Próximo número consecutivo a generar.
    /// </summary>
    public string Current { get; set; } = string.Empty;
}
