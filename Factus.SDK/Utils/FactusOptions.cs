namespace Factus.SDK.Utils;

/// <summary>Cuenta de Factus con la que trabaja el SDK.</summary>
public class FactusOptions
{
    public const string SectionName = "Factus";

    /// <summary>Ambiente de pruebas.</summary>
    public const string SandboxUrl = "https://api-sandbox.factus.com.co";

    /// <summary>Ambiente de producción: los documentos tienen validez ante la DIAN.</summary>
    public const string ProductionUrl = "https://api.factus.com.co";

    /// <summary>Ambiente que se usa. Por defecto, el de pruebas.</summary>
    public string BaseUrl { get; set; } = SandboxUrl;
    public string ClientId { get; set; } = string.Empty;
    public string ClientSecret { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}