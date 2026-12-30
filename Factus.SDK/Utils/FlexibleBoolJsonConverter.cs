using System.Text.Json;
using System.Text.Json.Serialization;

namespace Factus.SDK.Utils;

/// <summary>
/// Factus documenta algunos campos booleanos (ej. "is_active"/"is_expired" en rangos de numeración)
/// de forma inconsistente entre endpoints: a veces como 0/1, a veces como true/false. Este converter
/// acepta cualquiera de las dos formas.
/// </summary>
internal sealed class FlexibleBoolJsonConverter : JsonConverter<bool>
{
    public override bool Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        return reader.TokenType switch
        {
            JsonTokenType.True => true,
            JsonTokenType.False => false,
            JsonTokenType.Number => reader.GetInt32() != 0,
            _ => throw new JsonException($"Cannot convert token type {reader.TokenType} to bool.")
        };
    }

    public override void Write(Utf8JsonWriter writer, bool value, JsonSerializerOptions options)
    {
        writer.WriteBooleanValue(value);
    }
}
