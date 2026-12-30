namespace Factus.SDK.Models.Invoices;

using System.Text.Json.Serialization;

/// <summary>
/// Solicitud para enviar correo con factura.
/// </summary>
public sealed class FactusSendEmailRequest
{
    /// <summary>
    /// Correo electrónico al cual se desea enviar la factura.
    /// </summary>
    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// PDF en Base64 (opcional). Si no se proporciona, se usa el PDF del sistema.
    /// </summary>
    [JsonPropertyName("pdf_base_64_encoded")]
    public string? PdfBase64Encoded { get; set; }
}

/// <summary>
/// Respuesta del API al enviar correo.
/// </summary>
public sealed class FactusSendEmailResponse
{
    /// <summary>
    /// Estado de la operación.
    /// </summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>
    /// Mensaje descriptivo.
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Errores de validación (si hay).
    /// </summary>
    [JsonPropertyName("errors")]
    public Dictionary<string, string>? Errors { get; set; }
}