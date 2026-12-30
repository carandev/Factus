using System.Text.Json;

namespace Factus.SDK.Models.Subscriptions;

public sealed class FactusSubscriptionResponse
{
    public string Status { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Grupos de documentos, cupos, estado y configuración de la suscripción activa.
    /// Factus no publica ningún ejemplo de response para este endpoint en su documentación
    /// ni en la colección oficial de Postman, así que se expone sin tipar en vez de inventar
    /// campos sin confirmar.
    /// </summary>
    public JsonElement? Data { get; set; }
}
