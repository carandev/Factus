namespace Factus.SDK.Models.Invoices;

/// <summary>Contenido del correo que Factus envía con un documento.</summary>
public sealed class FactusEmailContentResponse
{
    public string Status { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public FactusEmailContentData? Data { get; set; }
}

public sealed class FactusEmailContentData
{
    public string Subject { get; set; } = string.Empty;

    /// <summary>Archivo ZIP adjunto al correo, en Base64.</summary>
    public string AttachedDocument { get; set; } = string.Empty;
}
