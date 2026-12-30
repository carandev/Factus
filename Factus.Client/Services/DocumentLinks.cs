namespace Factus.Client.Services;

public sealed record DocumentLink(string Title, string Href, OperationKind Kind);

/// <summary>
/// Lo que se puede hacer con un documento ya emitido o listado: cada operación del mismo módulo que
/// recibe su número, referencia o ID, más los documentos que lo referencian.
/// </summary>
public static class DocumentLinks
{
    private static readonly Dictionary<string, string> PropertyByParameter = new()
    {
        ["number"] = "Number",
        ["referenceCode"] = "ReferenceCode",
        ["rangeId"] = "Id",
        ["billId"] = "Id",
    };

    private static readonly Dictionary<string, (string Title, string Module, string Field)[]> Related = new()
    {
        ["facturas"] = [("Crear nota crédito", "notas-credito", "BillNumber"), ("Crear nota débito", "notas-debito", "BillNumber")],
        ["documentos-soporte"] = [("Crear nota de ajuste", "notas-ajuste-soporte", "SupportDocumentNumber")],
        ["nominas"] = [("Crear ajuste", "ajustes-nomina", "PayrollNumber")],
    };

    public static IReadOnlyList<DocumentLink> For(ApiModule module, object? document, string? exceptSlug = null)
    {
        if (document is null)
            return [];

        var links = new List<DocumentLink>();

        foreach (var operation in module.Operations.Where(o => o.Slug != exceptSlug))
        {
            if (KeyOf(document, operation) is not { } value)
                continue;

            // Las consultas que solo piden la clave se ejecutan al abrir el enlace.
            var run = operation.Kind == OperationKind.Query && operation.Parameters.Count == 1 ? "&ejecutar=1" : string.Empty;
            links.Add(new(operation.Title, $"{operation.Href}?{KeyParameter(operation)}={Uri.EscapeDataString(value)}{run}", operation.Kind));
        }

        if (Related.TryGetValue(module.Slug, out var related) && Read(document, "Number") is { } number)
            links.AddRange(related.Select(r => new DocumentLink(r.Title, $"/{r.Module}/crear?{r.Field}={Uri.EscapeDataString(number)}", OperationKind.Create)));

        return links;
    }

    /// <summary>Valor del documento que identifica el recurso en una operación, si lo tiene.</summary>
    public static string? KeyOf(object document, Operation operation) =>
        KeyParameter(operation) is { } parameter ? Read(document, PropertyByParameter[parameter]) : null;

    private static string? KeyParameter(Operation operation) =>
        operation.Parameters.FirstOrDefault(p => PropertyByParameter.ContainsKey(p.Name!))?.Name;

    private static string? Read(object document, string property) =>
        document.GetType().GetProperty(property)?.GetValue(document)?.ToString() is { Length: > 0 } text ? text : null;
}
