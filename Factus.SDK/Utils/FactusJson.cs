using System.Text.Json;
using System.Text.Json.Serialization;
using Factus.SDK.Models.Invoices;

namespace Factus.SDK.Utils;

internal static class FactusJson
{
    // La API real cambia el tipo de un mismo campo entre endpoints y no siempre coincide con su
    // documentación. Los convertidores flexibles se aplican a todas las respuestas: si una factura ya se
    // emitió, un número en lugar de un texto no puede impedir leer el resultado.
    public static readonly JsonSerializerOptions Default = new(JsonSerializerDefaults.Web)
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Converters =
        {
            new FactusPaginationLinkConverter(),
            new FlexibleStringJsonConverter(),
            new FlexibleBoolJsonConverter(),
            new FlexibleCodeNameJsonConverter(),
            new FlexibleErrorsJsonConverter(),
            new JsonStringEnumConverter()
        }
    };
}
