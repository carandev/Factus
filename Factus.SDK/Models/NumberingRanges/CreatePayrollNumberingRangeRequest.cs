namespace Factus.SDK.Models.NumberingRanges;

/// <summary>
/// Request para crear un rango de numeración de nómina electrónica.
/// Endpoint: POST /v2/numbering-ranges/payrolls
/// </summary>
public sealed class CreatePayrollNumberingRangeRequest
{
    /// <summary>
    /// Código del tipo de documento (ej. "047" para nómina electrónica).
    /// </summary>
    public string Document { get; set; } = string.Empty;

    /// <summary>
    /// Prefijo alfanumérico del rango.
    /// </summary>
    public string Prefix { get; set; } = string.Empty;

    /// <summary>
    /// Próximo número consecutivo a generar.
    /// </summary>
    public string Current { get; set; } = string.Empty;
}
