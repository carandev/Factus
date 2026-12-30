using System.Net;
using System.Text.Json;
using Factus.SDK.Utils;

namespace Factus.SDK.Exceptions;

/// <summary>
/// Factus respondió con un código de error. Hereda de <see cref="HttpRequestException"/>, que también
/// cubre los fallos de red: esos no traen respuesta y llegan sin esta clase.
/// </summary>
public class FactusApiException : HttpRequestException
{
    private const int MaxBodyInMessage = 500;

    private static readonly IReadOnlyDictionary<string, IReadOnlyList<string>> NoErrors =
        new Dictionary<string, IReadOnlyList<string>>();

    public FactusApiException(HttpStatusCode statusCode, string responseBody)
        : this(statusCode, responseBody, Parse(responseBody))
    {
    }

    private FactusApiException(HttpStatusCode statusCode, string responseBody, (string? Message, IReadOnlyDictionary<string, IReadOnlyList<string>> Errors) parsed)
        : base(BuildMessage(statusCode, responseBody, parsed.Message, parsed.Errors), inner: null, statusCode)
    {
        ResponseBody = responseBody;
        ApiMessage = parsed.Message;
        Errors = parsed.Errors;
    }

    /// <summary>Mensaje que envió Factus, si la respuesta lo traía.</summary>
    public string? ApiMessage { get; }

    /// <summary>
    /// Mensajes por campo o regla, por ejemplo "items.0.name" o "FAK24". Los que Factus envía sin
    /// clave quedan bajo una clave vacía. Vacío si la respuesta no detalla errores.
    /// </summary>
    public IReadOnlyDictionary<string, IReadOnlyList<string>> Errors { get; }

    /// <summary>Cuerpo original de la respuesta.</summary>
    public string ResponseBody { get; }

    private static string BuildMessage(
        HttpStatusCode statusCode,
        string body,
        string? message,
        IReadOnlyDictionary<string, IReadOnlyList<string>> errors)
    {
        var text = message ?? (errors.Count > 0
            ? "la solicitud tiene errores"
            : body.Length > MaxBodyInMessage ? body[..MaxBodyInMessage] + "…" : body);

        var details = string.Join("; ", errors.Select(e =>
            e.Key.Length == 0 ? string.Join(", ", e.Value) : $"{e.Key}: {string.Join(", ", e.Value)}"));

        return $"Factus respondió {(int)statusCode}: {text}{(details.Length > 0 ? $" ({details})" : string.Empty)}";
    }

    private static (string?, IReadOnlyDictionary<string, IReadOnlyList<string>>) Parse(string body)
    {
        try
        {
            using var document = JsonDocument.Parse(body);
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object)
                return (null, NoErrors);

            // OAuth responde "error" y "error_description" en lugar de "message".
            var message = Text(root, "message") ?? Text(root, "error_description") ?? Text(root, "error");

            // Según el endpoint, "errors" viene en la raíz o dentro de "data".
            if (!root.TryGetProperty("errors", out var errors)
                && !(root.TryGetProperty("data", out var data)
                     && data.ValueKind == JsonValueKind.Object
                     && data.TryGetProperty("errors", out errors)))
            {
                return (message, NoErrors);
            }

            var collected = new Dictionary<string, List<string>>();
            Collect(errors, string.Empty, collected);
            return (message, collected.ToDictionary(e => e.Key, e => (IReadOnlyList<string>)e.Value));
        }
        catch (JsonException)
        {
            return (null, NoErrors);
        }
    }

    private static string? Text(JsonElement element, string name) =>
        element.TryGetProperty(name, out var value)
        && value.ValueKind == JsonValueKind.String
        && value.GetString() is { Length: > 0 } text
            ? text
            : null;

    private static void Collect(JsonElement element, string key, Dictionary<string, List<string>> errors)
    {
        switch (element.ValueKind)
        {
            case JsonValueKind.Object:
                foreach (var member in element.EnumerateObject())
                    Collect(member.Value, key.Length == 0 ? member.Name : $"{key}.{member.Name}", errors);
                break;
            case JsonValueKind.Array:
                foreach (var item in element.EnumerateArray())
                    Collect(item, key, errors);
                break;
            case JsonValueKind.Null:
                break;
            default:
                var message = element.ToString();
                var name = key.Length == 0 ? FactusRuleText.CodeOf(message) ?? key : key;
                if (!errors.TryGetValue(name, out var messages))
                    errors[name] = messages = [];
                messages.Add(message);
                break;
        }
    }
}
