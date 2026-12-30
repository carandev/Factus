using Factus.SDK.Models.Acquirers;

namespace Factus.SDK.Contracts;

public interface IFactusAcquirerClient
{
    /// <summary>
    /// Consulta los datos (nombre, email) de un adquiriente/cliente por su identificación,
    /// según lo que la DIAN tenga registrado.
    /// </summary>
    Task<FactusAcquirerResponse?> GetAcquirerAsync(
        string identificationDocumentCode,
        string identificationNumber,
        CancellationToken cancellationToken = default);
}
