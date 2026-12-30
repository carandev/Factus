namespace Factus.SDK.Models.Invoices;

/// <summary>
/// Municipio de Colombia con su departamento.
/// </summary>
public sealed class FactusMunicipality
{
    /// <summary>
    /// Código único del municipio (ej: "68679" para San Gil).
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// Nombre del municipio.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Información del departamento.
    /// </summary>
    public FactusCodeName Department { get; set; } = new();
}