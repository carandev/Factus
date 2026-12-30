using System.Reflection;
using System.Text.Json;

namespace Factus.Client.Services;

/// <summary>Nombre legible y explicación de cada campo, a partir de la documentación oficial (Datos/campos.json).</summary>
public static class FieldHelp
{
    private sealed record Entry(string? Label, string? Help);

    private static readonly Dictionary<string, Entry> Entries =
        JsonSerializer.Deserialize<Dictionary<string, Entry>>(ReferenceData.Read("campos.json"), SdkJson.Options)!;

    // Cómo se llama un elemento suelto de cada lista.
    private static readonly Dictionary<string, string> Singular = new()
    {
        ["Items"] = "Producto",
        ["PaymentDetails"] = "Pago",
        ["Taxes"] = "Impuesto",
        ["WithholdingTaxes"] = "Autorretención",
        ["AllowanceCharges"] = "Descuento o recargo",
        ["PrepaymentDetails"] = "Anticipo",
        ["Advance"] = "Anticipo",
        ["RelatedDocuments"] = "Documento",
        ["AdditionalProperties"] = "Característica",
        ["BrandNames"] = "Marca",
        ["ModelNames"] = "Modelo",
        ["Responsibilities"] = "Responsabilidad",
        ["PaymentDates"] = "Fecha",
    };

    public static string Label(PropertyInfo property) =>
        Find(property, entry => entry.Label) ?? SdkJson.NameOf(property);

    /// <summary>Para qué sirve el campo; si no está documentado, el comentario del SDK.</summary>
    public static string? Help(PropertyInfo property) =>
        Find(property, entry => entry.Help) ?? PropertyDocs.Summary(property);

    public static string ItemLabel(PropertyInfo list) => Singular.GetValueOrDefault(list.Name, "Registro");

    // Se busca primero "Clase.Propiedad" y después "Propiedad".
    private static string? Find(PropertyInfo property, Func<Entry, string?> select) =>
        Get($"{property.DeclaringType!.Name}.{property.Name}", select) ?? Get(property.Name, select);

    private static string? Get(string key, Func<Entry, string?> select) =>
        Entries.TryGetValue(key, out var entry) ? select(entry) : null;
}
