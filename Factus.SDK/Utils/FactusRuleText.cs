using System.Text.RegularExpressions;

namespace Factus.SDK.Utils;

/// <summary>Código de regla de los mensajes de la DIAN: "Regla: FAK08, Notificación: …".</summary>
internal static partial class FactusRuleText
{
    public static string? CodeOf(string message) =>
        Pattern().Match(message) is { Success: true } match ? match.Groups[1].Value : null;

    [GeneratedRegex(@"^\s*Regla:\s*(\w+)", RegexOptions.CultureInvariant)]
    private static partial Regex Pattern();
}
