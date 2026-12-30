namespace Factus.SDK.Models.NumberingRanges;

/// <summary>
/// Request para actualizar el consecutivo actual de un rango de numeración (facturación o nómina).
/// Endpoint: PATCH .../{id}/current
/// </summary>
public sealed class UpdateNumberingRangeConsecutiveRequest
{
    /// <summary>
    /// Número actual del consecutivo.
    /// </summary>
    public int Current { get; set; }
}
