namespace Factus.SDK.Models.Companies;

/// <summary>
/// Response de actualizar el logo de la empresa. Factus no publica un ejemplo de response
/// para este endpoint en su documentación — este shape es una suposición razonable, no
/// confirmada contra un response real (pendiente de validar contra sandbox).
/// </summary>
public sealed class FactusUpdateLogoResponse
{
    public string? UrlLogo { get; set; }
}
