namespace Factus.SDK.Models.Invoices;

using System.Text.Json.Serialization;

/// <summary>
/// Respuesta del API para descarga de PDF de factura.
/// </summary>
public sealed class FactusInvoicePdfResponse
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
    /// Datos del PDF.
    /// </summary>
    public FactusInvoicePdfData? Data { get; set; }
}

/// <summary>
/// Datos del PDF.
/// </summary>
public sealed class FactusInvoicePdfData
{
    /// <summary>
    /// Nombre del archivo (sin extensión).
    /// </summary>
    [JsonPropertyName("file_name")]
    public string FileName { get; set; } = string.Empty;

    /// <summary>
    /// Contenido del PDF en Base64.
    /// </summary>
    [JsonPropertyName("pdf_base_64_encoded")]
    public string PdfBase64Encoded { get; set; } = string.Empty;
}

/// <summary>
/// Respuesta del API para descarga de XML de factura.
/// </summary>
public sealed class FactusInvoiceXmlResponse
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
    /// Datos del XML.
    /// </summary>
    public FactusInvoiceXmlData? Data { get; set; }
}

/// <summary>
/// Datos del XML.
/// </summary>
public sealed class FactusInvoiceXmlData
{
    /// <summary>
    /// Nombre del archivo (sin extensión).
    /// </summary>
    [JsonPropertyName("file_name")]
    public string FileName { get; set; } = string.Empty;

    /// <summary>
    /// Contenido del XML en Base64.
    /// </summary>
    [JsonPropertyName("xml_base_64_encoded")]
    public string XmlBase64Encoded { get; set; } = string.Empty;
}