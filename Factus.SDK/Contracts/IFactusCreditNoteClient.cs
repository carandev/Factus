using Factus.SDK.Models.CreditNotes;
using Factus.SDK.Models.Invoices;

namespace Factus.SDK.Contracts;

public interface IFactusCreditNoteClient
{
    /// <summary>
    /// Crea y valida una nota crédito.
    /// </summary>
    Task<FactusCreditNoteResponse?> CreateCreditNoteAsync(
        CreateCreditNoteRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene una nota crédito por su número.
    /// </summary>
    Task<FactusCreditNoteResponse?> GetCreditNoteAsync(
        string number,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Lista notas crédito con filtros y paginación.
    /// </summary>
    Task<FactusCreditNoteListResponse?> GetCreditNotesAsync(
        FactusCreditNoteListFilter? filter = null,
        int page = 1,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Elimina una nota crédito por su código de referencia.
    /// Solo funciona para notas crédito NO validadas por la DIAN.
    /// </summary>
    Task<FactusInvoiceDeleteResponse?> DeleteCreditNoteAsync(
        string referenceCode,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Descarga el PDF de una nota crédito validada.
    /// </summary>
    Task<FactusInvoicePdfResponse?> DownloadPdfAsync(
        string number,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Descarga el XML de una nota crédito validada.
    /// </summary>
    Task<FactusInvoiceXmlResponse?> DownloadXmlAsync(
        string number,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Descarga el XML AttachedDocument de una nota crédito validada.
    /// </summary>
    Task<FactusInvoiceXmlResponse?> DownloadAttachedDocumentXmlAsync(
        string number,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene el contenido del correo electrónico de la nota crédito.
    /// </summary>
    Task<FactusEmailContentResponse?> GetEmailContentAsync(
        string number,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Envía la nota crédito por correo electrónico al cliente.
    /// </summary>
    Task<FactusSendEmailResponse?> SendEmailAsync(
        string number,
        FactusSendEmailRequest request,
        CancellationToken cancellationToken = default);
}
