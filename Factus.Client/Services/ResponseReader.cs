using System.Collections;
using System.Reflection;
using System.Text.Json;
using Factus.SDK.Models.Invoices;

namespace Factus.Client.Services;

/// <summary>Página de resultados de un listado del SDK.</summary>
public sealed record ListPage(IList Items, FactusInvoiceListPagination? Pagination);

public sealed record ResponseFile(string FileName, string ContentType, string Base64);

/// <summary>Interpreta las respuestas del SDK sin depender de cada tipo.</summary>
public static class ResponseReader
{
    /// <summary>El contenido útil: el "data" de la respuesta, o ella misma si no lo tiene.</summary>
    public static object? Payload(object? response)
    {
        var data = response?.GetType().GetProperty("Data");
        return data is null ? response : data.GetValue(response);
    }

    public static ListPage? AsList(object? response)
    {
        var payload = Payload(response);

        if (payload is IList items)
            return new(items, Get<FactusInvoiceListPagination>(response, "Pagination"));

        return payload is not JsonElement && Payload(payload) is IList nested
            ? new(nested, Get<FactusInvoiceListPagination>(payload, "Pagination"))
            : null;
    }

    public static ResponseFile? AsFile(object? response) => Payload(response) switch
    {
        FactusInvoicePdfData { PdfBase64Encoded.Length: > 0 } pdf => new(WithExtension(pdf.FileName, ".pdf"), "application/pdf", pdf.PdfBase64Encoded),
        FactusInvoiceXmlData { XmlBase64Encoded.Length: > 0 } xml => new(WithExtension(xml.FileName, ".xml"), "application/xml", xml.XmlBase64Encoded),
        _ => null
    };

    /// <summary>
    /// El documento que describe la respuesta: el que tiene número o ID. Las respuestas de creación lo
    /// traen dentro de "data", a veces un nivel más abajo ("data.bill").
    /// </summary>
    public static object? AsDocument(object? response)
    {
        var payload = Payload(response);
        if (payload is null or IList or JsonElement or string)
            return null;

        if (IsDocument(payload))
            return payload;

        return payload.GetType().GetProperties()
            .Where(p => p.PropertyType.IsClass && p.PropertyType != typeof(string) && p.GetIndexParameters().Length == 0)
            .Select(p => p.GetValue(payload))
            .FirstOrDefault(value => value is not null and not IList && IsDocument(value));
    }

    /// <summary>Mensajes de error de una respuesta rechazada, en cualquiera de las formas que usa Factus.</summary>
    public static IReadOnlyList<string> ErrorMessages(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return [];

        try
        {
            using var document = JsonDocument.Parse(json);
            var messages = new List<string>();

            if (document.RootElement.ValueKind == JsonValueKind.Object)
            {
                foreach (var member in document.RootElement.EnumerateObject())
                {
                    if (member.Name is "message" or "error" or "error_description")
                        Collect(member.Value, null, messages);
                    else if (member.Name is "errors" or "data")
                        CollectErrors(member.Value, messages);
                }
            }

            return [.. messages.Distinct()];
        }
        catch (JsonException)
        {
            return [json.Length > 300 ? json[..300] + "…" : json];
        }
    }

    private static void CollectErrors(JsonElement element, List<string> messages)
    {
        if (element.ValueKind == JsonValueKind.Object && element.TryGetProperty("errors", out var nested))
            element = nested;

        Collect(element, null, messages);
    }

    private static void Collect(JsonElement element, string? field, List<string> messages)
    {
        switch (element.ValueKind)
        {
            case JsonValueKind.Object:
                foreach (var member in element.EnumerateObject())
                    Collect(member.Value, member.Name, messages);
                break;
            case JsonValueKind.Array:
                foreach (var item in element.EnumerateArray())
                    Collect(item, field, messages);
                break;
            case JsonValueKind.Null or JsonValueKind.Undefined:
                break;
            default:
                messages.Add(field is null ? element.ToString() : $"{field}: {element}");
                break;
        }
    }

    private static bool IsDocument(object value) =>
        value.GetType().GetProperty("Number") is not null || value.GetType().GetProperty("Id") is not null;

    private static T? Get<T>(object? source, string property) where T : class =>
        source?.GetType().GetProperty(property)?.GetValue(source) as T;

    private static string WithExtension(string name, string extension)
    {
        if (string.IsNullOrWhiteSpace(name))
            name = "documento";

        return name.EndsWith(extension, StringComparison.OrdinalIgnoreCase) ? name : name + extension;
    }
}
