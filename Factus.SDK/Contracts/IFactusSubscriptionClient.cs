using Factus.SDK.Models.Subscriptions;

namespace Factus.SDK.Contracts;

public interface IFactusSubscriptionClient
{
    /// <summary>
    /// Consulta el estado y detalles de la suscripción activa (grupos de documentos, cupos, configuración).
    /// </summary>
    Task<FactusSubscriptionResponse?> GetSubscriptionAsync(CancellationToken cancellationToken = default);
}
