using System.Reflection;

namespace Factus.Client.Services;

public sealed record FormStep(string Title, string Description, IReadOnlyList<PropertyInfo> Properties);

/// <summary>Reparte los campos de un documento en los pasos del asistente.</summary>
public static class FormSteps
{
    private static readonly (string Title, string Description, string[] Properties)[] Groups =
    [
        ("Documento", "Identificación del documento y cómo se numera.", []), // Recibe todo lo que no está en otro paso.
        ("Cliente", "A quién se le emite el documento.", ["Customer"]),
        ("Proveedor", "A quién le compras.", ["Provider"]),
        ("Productos", "Qué se vende o se compra, con sus impuestos.", ["Items"]),
        ("Pago", "Cómo se paga y qué ajusta el total.", ["PaymentDetails", "CashRoundingAmount", "AllowanceCharges", "PrepaymentDetails", "Currency"]),
        ("Adicionales", "Datos que solo piden algunos documentos. Si no los necesitas, continúa.", ["Establishment", "BillingPeriod", "OrderReference", "RelatedDocuments", "Health", "Beneficiary"]),
        ("Trabajador", "Quién recibe el pago.", ["Worker"]),
        ("Devengados", "Lo que gana el trabajador en el período.", ["Accruals"]),
        ("Deducciones", "Lo que se le descuenta al trabajador.", ["Deductions"]),
    ];

    /// <summary>Los pasos del modelo, o ninguno si cabe bien en un solo formulario.</summary>
    public static IReadOnlyList<FormStep> For(Type type)
    {
        var properties = ModelFactory.EditableProperties(type);
        var assigned = Groups.SelectMany(g => g.Properties).ToHashSet();

        var steps = Groups
            .Select(g => new FormStep(g.Title, g.Description, g.Properties.Length == 0
                ? [.. properties.Where(p => !assigned.Contains(p.Name))]
                : [.. g.Properties.Select(name => properties.FirstOrDefault(p => p.Name == name)).OfType<PropertyInfo>()]))
            .Where(step => step.Properties.Count > 0)
            .ToArray();

        return steps.Length >= 3 ? steps : [];
    }

    /// <summary>Paso donde está el campo de una ruta como "items[0].price", o -1.</summary>
    public static int IndexOf(IReadOnlyList<FormStep> steps, string path)
    {
        var root = path.Split('.', '[')[0];
        return steps.ToList().FindIndex(step => step.Properties.Any(p => SdkJson.NameOf(p) == root));
    }
}
