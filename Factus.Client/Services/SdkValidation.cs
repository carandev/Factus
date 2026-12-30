using System.Collections;
using Factus.SDK.Models.Invoices;
using Factus.SDK.Models.Payrolls;
using Factus.SDK.Validation;

namespace Factus.Client.Services;

/// <summary>Un problema y la ruta JSON del campo que lo causa, por ejemplo "items[0].price".</summary>
public sealed record ValidationIssue(string Path, string Message);

/// <summary>Busca obligatorios vacíos y aplica el validador del SDK a los modelos que lo tienen.</summary>
public static class SdkValidation
{
    public static IReadOnlyList<ValidationIssue> Validate(object? model)
    {
        if (model is null)
            return [];

        var result = model switch
        {
            // Una factura importada ya fue validada por la DIAN.
            ImportInvoiceRequest => null,
            CreateInvoiceRequest invoice => CreateInvoiceRequestValidator.Validate(invoice),
            CreatePayrollRequest payroll => CreatePayrollRequestValidator.Validate(payroll),
            _ => null
        };

        return [.. Missing(model, string.Empty), .. result?.Errors.Select(e => new ValidationIssue(e.Path, e.Message)) ?? []];
    }

    private static IEnumerable<ValidationIssue> Missing(object model, string prefix)
    {
        foreach (var property in ModelFactory.EditableProperties(model.GetType()))
        {
            var path = prefix + SdkJson.NameOf(property);
            var value = property.GetValue(model);

            // Las listas de un elemento, como las autorretenciones, pueden ir vacías aunque no sean anulables.
            if (PropertyDocs.IsRequired(property) && value is (null or "" or ICollection { Count: 0 })
                && (prefix.Length == 0 || value is not ICollection))
            {
                yield return new(path, $"«{FieldHelp.Label(property)}» es obligatorio y está vacío.");
                continue;
            }

            if (value is null || ModelTypes.IsScalar(property.PropertyType))
                continue;

            if (value is IList list)
            {
                for (var i = 0; i < list.Count; i++)
                {
                    if (list[i] is { } item and not string)
                    {
                        foreach (var issue in Missing(item, $"{path}[{i}]."))
                            yield return issue;
                    }
                }
            }
            else
            {
                foreach (var issue in Missing(value, $"{path}."))
                    yield return issue;
            }
        }
    }
}
