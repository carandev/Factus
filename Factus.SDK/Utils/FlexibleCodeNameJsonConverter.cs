using System.Text.Json;
using System.Text.Json.Serialization;
using Factus.SDK.Models.Invoices;

namespace Factus.SDK.Utils;

/// <summary>
/// Factus envía los códigos como objeto {code, name}, como el código suelto o, cuando no aplican, como
/// una lista vacía. Este converter acepta las tres formas.
/// </summary>
internal sealed class FlexibleCodeNameJsonConverter : JsonConverter<FactusCodeName>
{
    public override FactusCodeName? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var element = JsonElement.ParseValue(ref reader);

        return element.ValueKind switch
        {
            JsonValueKind.Object => new FactusCodeName { Code = Text(element, "code"), Name = Text(element, "name") },
            JsonValueKind.String or JsonValueKind.Number => new FactusCodeName { Code = element.ToString() },
            JsonValueKind.Array when element.GetArrayLength() == 0 => null,
            _ => throw new JsonException($"Cannot convert {element.ValueKind} to a code and name.")
        };
    }

    public override void Write(Utf8JsonWriter writer, FactusCodeName value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        writer.WriteString("code", value.Code);
        writer.WriteString("name", value.Name);
        writer.WriteEndObject();
    }

    private static string Text(JsonElement element, string name) =>
        element.TryGetProperty(name, out var value) ? value.ToString() : string.Empty;
}
