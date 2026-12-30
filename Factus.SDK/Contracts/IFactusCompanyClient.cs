using Factus.SDK.Models.Companies;

namespace Factus.SDK.Contracts;

public interface IFactusCompanyClient
{
    /// <summary>
    /// Obtiene la información de la empresa autenticada.
    /// </summary>
    Task<FactusCompanyResponse?> GetCompanyAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Actualiza los datos de la empresa autenticada.
    /// Los valores enviados deben coincidir con lo registrado en el RUT.
    /// </summary>
    Task<FactusCompanyResponse?> UpdateCompanyAsync(
        UpdateCompanyRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Actualiza el logo de la empresa. Debe ser PNG o JPG, menor a 200 KB,
    /// con dimensiones iguales o menores a 300x300 píxeles.
    /// </summary>
    Task<FactusUpdateLogoResponse?> UpdateLogoAsync(
        Stream imageContent,
        string fileName,
        CancellationToken cancellationToken = default);
}
