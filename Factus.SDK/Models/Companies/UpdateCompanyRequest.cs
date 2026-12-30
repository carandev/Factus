namespace Factus.SDK.Models.Companies;

/// <summary>Datos de la empresa para actualizarla. Se envían todos, no solo los que cambian.</summary>
public sealed class UpdateCompanyRequest
{
    public string LegalOrganizationCode { get; set; } = string.Empty;

    /// <summary>
    /// Razón social. Null cuando la organización es persona natural.
    /// </summary>
    public string? Company { get; set; }

    /// <summary>
    /// Nombres. Null cuando la organización es persona jurídica.
    /// </summary>
    public string? Names { get; set; }

    /// <summary>
    /// Apellidos. Null cuando la organización es persona jurídica.
    /// </summary>
    public string? Surnames { get; set; }

    /// <summary>
    /// Códigos de responsabilidad fiscal separados por coma.
    /// </summary>
    public string Responsibilities { get; set; } = string.Empty;

    public string EconomicActivity { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public string? TradeName { get; set; }

    public string? RegistrationCode { get; set; }

    public string Phone { get; set; } = string.Empty;

    public string MunicipalityCode { get; set; } = string.Empty;

    public string TributeCode { get; set; } = string.Empty;
}
