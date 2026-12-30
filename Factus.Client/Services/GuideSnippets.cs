using System.Net;
using System.Text.RegularExpressions;

namespace Factus.Client.Services;

/// <summary>Fragmentos de Guia/Ejemplos.cs, listos para mostrar en la guía.</summary>
public static partial class GuideSnippets
{
    private static readonly IReadOnlyDictionary<string, string> Snippets = Load();

    public static string Code(string name) => Snippets[name];

    /// <summary>Codifica el código como HTML y marca comentarios, textos y palabras clave.</summary>
    public static string Highlight(string code)
    {
        var html = new System.Text.StringBuilder();
        var position = 0;

        foreach (Match match in Tokens().Matches(code))
        {
            html.Append(WebUtility.HtmlEncode(code[position..match.Index]));
            var kind = match.Groups["c"].Success ? "c" : match.Groups["s"].Success ? "s" : "k";
            html.Append($"<span class=\"code-{kind}\">{WebUtility.HtmlEncode(match.Value)}</span>");
            position = match.Index + match.Length;
        }

        return html.Append(WebUtility.HtmlEncode(code[position..])).ToString();
    }

    private static Dictionary<string, string> Load()
    {
        using var reader = new StreamReader(typeof(GuideSnippets).Assembly.GetManifestResourceStream("guia.cs")!);

        return Regions().Matches(reader.ReadToEnd().ReplaceLineEndings("\n"))
            .ToDictionary(m => m.Groups["name"].Value, m => Unindent(m.Groups["code"].Value));
    }

    private static string Unindent(string code)
    {
        var lines = code.Split('\n');
        var indent = lines.Where(l => l.Trim().Length > 0).Min(l => l.Length - l.TrimStart().Length);
        return string.Join('\n', lines.Select(l => l.Length > indent ? l[indent..] : l.Trim())).TrimEnd();
    }

    [GeneratedRegex(@"#region (?<name>\S+)\n(?<code>.*?)\n\s*#endregion", RegexOptions.Singleline)]
    private static partial Regex Regions();

    [GeneratedRegex("""(?<c>//[^\n]*)|(?<s>\$?"[^"\n]*")|\b(?:var|new|await|async|try|catch|foreach|in|return|false|true|dotnet)\b""", RegexOptions.CultureInvariant)]
    private static partial Regex Tokens();
}
