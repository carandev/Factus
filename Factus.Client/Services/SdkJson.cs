using System.Reflection;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Factus.Client.Services;

/// <summary>Las convenciones JSON del SDK (snake_case, sin nulos), legibles para mostrar en pantalla.</summary>
public static class SdkJson
{
    public static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        WriteIndented = true
    };

    public static string NameOf(PropertyInfo property) =>
        property.GetCustomAttribute<JsonPropertyNameAttribute>()?.Name
        ?? JsonNamingPolicy.SnakeCaseLower.ConvertName(property.Name);

    /// <summary>Indenta un JSON; si el texto no lo es, lo devuelve igual.</summary>
    public static string Format(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return "(vacío)";

        try
        {
            using var document = JsonDocument.Parse(text);
            return JsonSerializer.Serialize(document, Options);
        }
        catch (JsonException)
        {
            return text;
        }
    }
}
