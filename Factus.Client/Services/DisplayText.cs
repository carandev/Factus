using System.Collections;
using System.Reflection;
using Factus.SDK.Models.Invoices;

namespace Factus.Client.Services;

/// <summary>Texto corto para mostrar cualquier valor del SDK.</summary>
public static class DisplayText
{
    public static bool IsSimple(Type type) => ModelTypes.IsScalar(type) || type == typeof(FactusCodeName);

    public static string For(object? value) => value switch
    {
        null or "" => "—",
        bool flag => flag ? "Sí" : "No",
        FactusCodeName { Code.Length: > 0, Name.Length: > 0 } code => $"{code.Code} · {code.Name}",
        FactusCodeName code => code.Code is { Length: > 0 } onlyCode ? onlyCode : code.Name is { Length: > 0 } name ? name : "—",
        IDictionary { Count: 0 } => "—",
        IDictionary map => string.Join("; ", map.Keys.Cast<object>().Select(key => $"{key}: {map[key]}")),
        IList list => $"{list.Count}",
        _ when IsSimple(value.GetType()) => value.ToString()!,
        // Cliente, proveedor o trabajador: lo identifica su nombre.
        _ => new[] { "Names", "Company", "TradeName", "Name", "Identification" }
                .Select(property => value.GetType().GetProperty(property)?.GetValue(value) as string)
                .FirstOrDefault(text => !string.IsNullOrEmpty(text)) ?? "—"
    };

    // Lo que permite reconocer un documento o un rango de un vistazo.
    private static readonly string[] KeyNames =
        ["Id", "Number", "ReferenceCode", "DocumentName", "Prefix", "ResolutionNumber", "Current", "Customer", "Provider", "CompanyName", "IssueDate", "Total", "IsValidated", "IsActive", "CreatedAt"];

    private const int MaxColumns = 6;

    /// <summary>Columnas que caben sin desplazar la tabla; las demás se piden aparte.</summary>
    public static PropertyInfo[] KeyColumns(PropertyInfo[] columns)
    {
        if (columns.Length <= MaxColumns)
            return columns;

        PropertyInfo[] key = [.. KeyNames.Select(name => columns.FirstOrDefault(c => c.Name == name)).OfType<PropertyInfo>().Take(MaxColumns)];
        return key.Length < 3 ? [.. columns.Take(MaxColumns)] : key;
    }

    public static PropertyInfo[] Columns(Type itemType) =>
        [.. itemType.GetProperties().Where(p => p.GetIndexParameters().Length == 0 && ModelTypes.ListItemType(p.PropertyType) is null)];
}
