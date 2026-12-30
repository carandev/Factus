namespace Factus.SDK.Models.Invoices;

/// <summary>
/// Documento relacionado para CreateInvoiceRequest.
/// </summary>
public sealed class CreateInvoiceRelatedDocument
{
    /// <summary>
    /// Código del tipo de documento.
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// Fecha de emisión (YYYY-MM-DD).
    /// </summary>
    public string IssueDate { get; set; } = string.Empty;

    /// <summary>
    /// Número del documento.
    /// </summary>
    public string Number { get; set; } = string.Empty;
}