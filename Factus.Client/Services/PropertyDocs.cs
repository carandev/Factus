using System.Reflection;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Factus.SDK.Helpers;

namespace Factus.Client.Services;

/// <summary>Los comentarios del SDK, usados como ayuda de cada campo.</summary>
public static partial class PropertyDocs
{
    private static readonly Dictionary<string, string> Summaries = Load();
    private static readonly NullabilityInfoContext Nullability = new();
    private static readonly Lock NullabilityLock = new();

    public static string? Summary(PropertyInfo property) =>
        Summaries.GetValueOrDefault($"P:{property.DeclaringType!.FullName}.{property.Name}");

    /// <summary>Si el SDK declara el campo como obligatorio (tipo no anulable).</summary>
    public static bool IsRequired(PropertyInfo property)
    {
        if (property.PropertyType.IsValueType)
            return Nullable.GetUnderlyingType(property.PropertyType) is null;

        lock (NullabilityLock) // NullabilityInfoContext no admite uso concurrente
            return Nullability.Create(property).WriteState == NullabilityState.NotNull;
    }

    private static Dictionary<string, string> Load()
    {
        var path = Path.Combine(AppContext.BaseDirectory, $"{typeof(ServiceCollectionExtensions).Assembly.GetName().Name}.xml");
        if (!File.Exists(path))
            return [];

        return XDocument.Load(path).Descendants("member")
            .Where(m => m.Element("summary") is not null)
            .GroupBy(m => (string)m.Attribute("name")!)
            .ToDictionary(g => g.Key, g => Text(g.First().Element("summary")!));
    }

    private static string Text(XElement summary)
    {
        // <see cref="P:Espacio.Clase.Propiedad"/> se lee como "Propiedad".
        var parts = summary.Nodes().Select(node => node is XElement { IsEmpty: true } reference
            ? ((string?)reference.Attribute("cref") ?? (string?)reference.Attribute("langword"))?.Split('.')[^1]
            : (node as XElement)?.Value ?? node.ToString());

        return Spaces().Replace(System.Net.WebUtility.HtmlDecode(string.Concat(parts)), " ").Trim();
    }

    [GeneratedRegex(@"\s+")]
    private static partial Regex Spaces();
}
