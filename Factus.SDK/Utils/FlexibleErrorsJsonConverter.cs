using System.Text.Json;
using System.Text.Json.Serialization;

namespace Factus.SDK.Utils;

/// <summary>
/// Factus envía "errors" como objeto (regla → mensaje) en facturas y como lista en los demás documentos.
/// Este converter entrega siempre un diccionario: los mensajes de una lista quedan bajo su código de regla
/// ("Regla: FAK08, …") o, si no lo traen, bajo su posición.
/// </summary>
internal sealed class FlexibleErrorsJsonConverter : JsonConverter<Dictionary<string, string>>
{
    public override Dictionary<string, string>? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var element = JsonElement.ParseValue(ref reader);
        var errors = new Dictionary<string, string>();

        switch (element.ValueKind)
        {
            case JsonValueKind.Object:
                AddProperties(errors, element);
                return errors;

            case JsonValueKind.Array:
                var index = 0;
                foreach (var entry in element.EnumerateArray())
                {
                    if (entry.ValueKind == JsonValueKind.Object)
                        AddProperties(errors, entry);
                    else
                        Add(errors, FactusRuleText.CodeOf(entry.ToString()) ?? index.ToString(), entry);

                    index++;
                }

                return errors;

            case JsonValueKind.String:
                Add(errors, FactusRuleText.CodeOf(element.ToString()) ?? "0", element);
                return errors;

            default:
                throw new JsonException($"Cannot convert {element.ValueKind} to an errors dictionary.");
        }
    }

    public override void Write(Utf8JsonWriter writer, Dictionary<string, string> value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        foreach (var (key, message) in value)
            writer.WriteString(key, message);
        writer.WriteEndObject();
    }

    private static void AddProperties(Dictionary<string, string> errors, JsonElement element)
    {
        foreach (var property in element.EnumerateObject())
            Add(errors, property.Name, property.Value);
    }

    private static void Add(Dictionary<string, string> errors, string name, JsonElement value)
    {
        // Dos entradas pueden compartir clave: no se pierde ninguna.
        var key = name;
        for (var suffix = 2; errors.ContainsKey(key); suffix++)
            key = $"{name}#{suffix}";

        errors[key] = value.ToString();
    }
}
