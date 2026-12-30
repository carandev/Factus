using System.Reflection;
using System.Text.Json;
using Factus.SDK.Models.Invoices;
using Factus.SDK.ReferenceTables;

namespace Factus.Client.Services;

public sealed record PayloadExample(string Name, string Json);

/// <summary>Tablas de códigos y ejemplos tomados de la documentación oficial de Factus.</summary>
public static class ReferenceData
{
    private static readonly Assembly Assembly = typeof(ReferenceData).Assembly;

    public static IReadOnlyDictionary<string, List<FactusCodeName>> Tables { get; } =
        JsonSerializer.Deserialize<Dictionary<string, List<FactusCodeName>>>(Read("tablas.json"), SdkJson.Options)!;

    public static IReadOnlyList<PayloadExample> ExamplesFor(string? group)
    {
        if (group is null)
            return [];

        var prefix = $"ejemplos/{group}__";
        return [.. Assembly.GetManifestResourceNames()
            .Where(name => name.StartsWith(prefix, StringComparison.Ordinal))
            .Select(name => new PayloadExample(name[prefix.Length..^".json".Length], Read(name)))
            .OrderBy(example => !example.Name.StartsWith("Básic", StringComparison.Ordinal))
            .ThenBy(example => example.Name, StringComparer.CurrentCulture)];
    }

    /// <summary>Catálogos extensos, que se buscan escribiendo en vez de desplegarse.</summary>
    public static IReadOnlyList<FactusCodeName>? CatalogFor(string property) => property switch
    {
        "MunicipalityCode" => Municipalities.Value,
        "CountryCode" => FactusReferenceTables.Countries,
        "UnitMeasureCode" => FactusReferenceTables.UnitMeasures,
        _ => null
    };

    // Valores que la documentación enumera en el propio campo, sin tabla de códigos.
    private static readonly Dictionary<string, List<FactusCodeName>> FixedCodes = new()
    {
        ["Status"] = [Code("1", "Validado"), Code("0", "Pendiente por validar")],
        ["CompletedEvents"] = [Code("1", "Sin eventos pendientes"), Code("0", "Con eventos pendientes")],
        ["SchemeId"] = [Code("0", "Ingreso propio"), Code("1", "Ingreso para terceros")],
        ["CollectionConceptCode"] = [Code("COP", "Copago"), Code("CUO", "Cuota moderadora"), Code("PAC", "Pagos compartidos")],
        ["GenerationMode"] = [Code("1", "Por operación"), Code("2", "Acumulado semanal")],
    };

    private static FactusCodeName Code(string code, string name) => new() { Code = code, Name = name };

    /// <summary>Códigos válidos de un campo, o null si es de texto libre.</summary>
    public static IReadOnlyList<FactusCodeName>? OptionsFor(Type declaringType, string property, string? parentProperty)
    {
        var table = FieldTables.Find(declaringType.Name, property, parentProperty);
        return table is null ? FixedCodes.GetValueOrDefault(property) : Tables[table];
    }

    private static readonly Lazy<IReadOnlyList<FactusCodeName>> Municipalities = new(() =>
        [.. FactusReferenceTables.Municipalities.Select(m => new FactusCodeName { Code = m.Code, Name = $"{m.Name}, {m.Department.Name}" })]);

    internal static string Read(string resource)
    {
        using var reader = new StreamReader(Assembly.GetManifestResourceStream(resource)!);
        return reader.ReadToEnd();
    }
}
