using System.Collections;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using Factus.SDK.Models.Invoices;

namespace Factus.Client.Services;

/// <summary>Campo de la respuesta real que el SDK ignora o tipa distinto.</summary>
public sealed record ContractDifference(string Path, string Problem);

/// <summary>Compara la respuesta real de Factus con el tipo del SDK que la representa.</summary>
public static class ContractComparer
{
    public static IReadOnlyList<ContractDifference> Compare(string json, Type type)
    {
        try
        {
            using var document = JsonDocument.Parse(json);
            var differences = new Dictionary<string, ContractDifference>();
            Walk(document.RootElement, type, string.Empty, differences);
            return [.. differences.Values];
        }
        catch (JsonException)
        {
            return [new("(respuesta)", "No es un JSON válido")];
        }
    }

    private static void Walk(JsonElement element, Type type, string path, Dictionary<string, ContractDifference> differences)
    {
        type = Nullable.GetUnderlyingType(type) ?? type;

        if (element.ValueKind is JsonValueKind.Null || type == typeof(object) || type == typeof(JsonElement) || typeof(IDictionary).IsAssignableFrom(type))
            return;

        var itemType = ModelTypes.ListItemType(type);

        if (itemType is not null)
        {
            if (element.ValueKind != JsonValueKind.Array)
            {
                Add(differences, path, $"El SDK espera una lista y llegó {Describe(element)}");
                return;
            }

            foreach (var item in element.EnumerateArray())
                Walk(item, itemType, path + "[]", differences);

            return;
        }

        if (ModelTypes.IsScalar(type))
        {
            if (!Matches(element, type))
                Add(differences, path, $"El SDK espera {type.Name} y llegó {Describe(element)}");

            return;
        }

        // El SDK también acepta un código suelto o una lista vacía en su lugar.
        if (type == typeof(FactusCodeName) && element is not { ValueKind: JsonValueKind.Object })
            return;

        if (element.ValueKind != JsonValueKind.Object)
        {
            Add(differences, path, $"El SDK espera un objeto y llegó {Describe(element)}");
            return;
        }

        var properties = type.GetProperties().ToDictionary(SdkJson.NameOf);

        foreach (var member in element.EnumerateObject())
        {
            var memberPath = path.Length == 0 ? member.Name : $"{path}.{member.Name}";

            if (!properties.TryGetValue(member.Name, out var property))
                Add(differences, memberPath, "El SDK no modela este campo");
            else if (property.GetCustomAttribute<JsonConverterAttribute>() is null) // un converter propio acepta varias formas
                Walk(member.Value, property.PropertyType, memberPath, differences);
        }
    }

    private static bool Matches(JsonElement element, Type type)
    {
        // El SDK acepta números en los textos y 0 o 1 en los booleanos.
        if (type == typeof(string))
            return element.ValueKind is JsonValueKind.String or JsonValueKind.Number;

        if (type == typeof(bool))
            return element.ValueKind is JsonValueKind.True or JsonValueKind.False or JsonValueKind.Number;

        // Las opciones web de System.Text.Json aceptan números entre comillas.
        return element.ValueKind is JsonValueKind.Number or JsonValueKind.String;
    }

    private static string Describe(JsonElement element) => element.ValueKind switch
    {
        JsonValueKind.Object => "un objeto",
        JsonValueKind.Array => "una lista",
        JsonValueKind.String => "un texto",
        JsonValueKind.Number => "un número",
        _ => "un booleano"
    };

    private static void Add(Dictionary<string, ContractDifference> differences, string path, string problem) =>
        differences.TryAdd(path, new(path.Length == 0 ? "(raíz)" : path, problem));
}
