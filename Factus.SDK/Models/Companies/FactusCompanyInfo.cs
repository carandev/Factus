using Factus.SDK.Models.Invoices;

namespace Factus.SDK.Models.Companies;

public sealed class FactusCompanyResponse
{
    public string Status { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public FactusCompanyInfo? Data { get; set; }
}

/// <summary>Empresa dueña de la cuenta de Factus.</summary>
public sealed class FactusCompanyInfo
{
    public string? UrlLogo { get; set; }
    public string Nit { get; set; } = string.Empty;
    public string? Dv { get; set; }

    /// <summary>Razón social.</summary>
    public string? Company { get; set; }

    public string? TradeName { get; set; }
    public string? Names { get; set; }
    public string? Surnames { get; set; }

    /// <summary>Nombre que aparece en la representación gráfica.</summary>
    public string? GraphicRepresentationName { get; set; }

    /// <summary>Matrícula mercantil.</summary>
    public string? RegistrationCode { get; set; }

    public string? EconomicActivity { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public FactusCodeName? Tribute { get; set; }
    public FactusCodeName? LegalOrganization { get; set; }
    public FactusMunicipality? Municipality { get; set; }
    public List<FactusCodeName> Responsibilities { get; set; } = [];
    public string? CreatedAt { get; set; }
    public string? UpdatedAt { get; set; }

    /// <summary>Copia los datos actuales en una solicitud, para cambiar solo lo necesario.</summary>
    public UpdateCompanyRequest ToUpdateRequest() => new()
    {
        LegalOrganizationCode = LegalOrganization?.Code ?? string.Empty,
        Company = Company,
        Names = Names,
        Surnames = Surnames,
        TradeName = TradeName,
        RegistrationCode = RegistrationCode,
        EconomicActivity = EconomicActivity ?? string.Empty,
        Email = Email ?? string.Empty,
        Address = Address ?? string.Empty,
        Phone = Phone ?? string.Empty,
        MunicipalityCode = Municipality?.Code ?? string.Empty,
        TributeCode = Tribute?.Code ?? string.Empty,
        Responsibilities = string.Join(",", Responsibilities.Select(r => r.Code))
    };
}
