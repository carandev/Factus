using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Factus.SDK.Utils;

/// <summary>
/// Factus documenta algunos campos (ej. "current" en rangos de numeración) de forma inconsistente
/// entre endpoints: a veces como string JSON, a veces como número JSON. Este converter acepta
/// cualquiera de las dos formas y las expone como string en C#.
/// </summary>
internal sealed class FlexibleStringJsonConverter : JsonConverter<string?>
{
    public override string? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        return reader.TokenType switch
        {
            JsonTokenType.String => reader.GetString(),
            JsonTokenType.Null => null,
            JsonTokenType.Number => reader.TryGetInt64(out var l) ? l.ToString(CultureInfo.InvariantCulture) : reader.GetDecimal().ToString(CultureInfo.InvariantCulture),
            _ => throw new JsonException($"Cannot convert token type {reader.TokenType} to string.")
        };
    }

    public override void Write(Utf8JsonWriter writer, string? value, JsonSerializerOptions options)
    {
        if (value is null)
            writer.WriteNullValue();
        else
            writer.WriteStringValue(value);
    }
}
