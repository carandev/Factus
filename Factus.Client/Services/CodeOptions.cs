using Factus.SDK.Models.Invoices;
using Trazos.UI.Components;

namespace Factus.Client.Services;

public static class CodeOptions
{
    public static IReadOnlyList<SelectOption<string>> Build(IEnumerable<FactusCodeName> codes, string? current, bool optional)
    {
        var options = codes.Select(c => new SelectOption<string>(c.Code, $"{c.Code} · {c.Name}")).ToList();

        // Un código fuera de la tabla (por ejemplo, escrito en la vista JSON) no se pierde.
        if (!string.IsNullOrEmpty(current) && options.All(o => o.Value != current))
            options.Insert(0, new(current, current));

        if (optional || string.IsNullOrEmpty(current))
            options.Insert(0, new(string.Empty, optional ? "— Sin enviar —" : "— Elige un valor —"));

        return options;
    }
}
