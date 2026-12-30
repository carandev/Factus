using System.Reflection;
using System.Text.Json;
using Factus.SDK.Models.Invoices;

namespace Factus.SDK.ReferenceTables;

/// <summary>
/// Tablas de referencia estáticas publicadas por Factus (países, monedas, municipios, unidades de medida).
/// No son endpoints HTTP: Factus las documenta como datos estáticos para que el consumidor no los hardcodee.
/// Los datos se embeben en el SDK y se cargan una sola vez.
/// </summary>
public static class FactusReferenceTables
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
    };

    private static readonly Lazy<IReadOnlyList<FactusCodeName>> LazyCountries =
        new(() => LoadCodeNameList("countries.json"));

    private static readonly Lazy<IReadOnlyList<FactusCodeName>> LazyCurrencies =
        new(() => LoadCodeNameList("currencies.json"));

    private static readonly Lazy<IReadOnlyList<FactusMunicipality>> LazyMunicipalities =
        new(() => LoadResource<List<FactusMunicipality>>("municipalities.json") ?? []);

    private static readonly Lazy<IReadOnlyList<FactusCodeName>> LazyUnitMeasures =
        new(() => LoadCodeNameList("unit-measures.json"));

    /// <summary>
    /// Países (código ISO de 2 letras + nombre en español). ~249 entradas.
    /// </summary>
    public static IReadOnlyList<FactusCodeName> Countries => LazyCountries.Value;

    /// <summary>
    /// Monedas (código ISO de 3 letras + nombre en español). ~178 entradas.
    /// </summary>
    public static IReadOnlyList<FactusCodeName> Currencies => LazyCurrencies.Value;

    /// <summary>
    /// Municipios de Colombia (código DIVIPOLA de 5 dígitos + nombre + departamento). ~1122 entradas.
    /// </summary>
    public static IReadOnlyList<FactusMunicipality> Municipalities => LazyMunicipalities.Value;

    /// <summary>
    /// Unidades de medida (código alfanumérico + nombre en español). ~1093 entradas.
    /// </summary>
    public static IReadOnlyList<FactusCodeName> UnitMeasures => LazyUnitMeasures.Value;

    private static IReadOnlyList<FactusCodeName> LoadCodeNameList(string resourceFileName) =>
        LoadResource<List<FactusCodeName>>(resourceFileName) ?? [];

    private static T? LoadResource<T>(string resourceFileName)
    {
        Assembly assembly = typeof(FactusReferenceTables).Assembly;
        string resourceName = $"Factus.SDK.Resources.{resourceFileName}";

        using Stream? stream = assembly.GetManifestResourceStream(resourceName);
        if (stream is null)
        {
            throw new InvalidOperationException(
                $"Embedded resource '{resourceName}' not found. Available resources: " +
                string.Join(", ", assembly.GetManifestResourceNames()));
        }

        return JsonSerializer.Deserialize<T>(stream, JsonOptions);
    }
}
