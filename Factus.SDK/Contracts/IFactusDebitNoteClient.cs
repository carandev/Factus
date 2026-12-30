using Factus.SDK.Models.DebitNotes;
using Factus.SDK.Models.Invoices;

namespace Factus.SDK.Contracts;

public interface IFactusDebitNoteClient
{
    /// <summary>
    /// Crea y valida una nota débito.
    /// </summary>
    Task<FactusDebitNoteResponse?> CreateDebitNoteAsync(
        CreateDebitNoteRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene una nota débito por su número.
    /// </summary>
    Task<FactusDebitNoteResponse?> GetDebitNoteAsync(
        string number,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Lista notas débito con filtros y paginación.
    /// </summary>
    Task<FactusDebitNoteListResponse?> GetDebitNotesAsync(
        FactusDebitNoteListFilter? filter = null,
        int page = 1,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Elimina una nota débito por su código de referencia.
    /// Solo funciona para notas débito NO validadas por la DIAN.
    /// </summary>
    Task<FactusInvoiceDeleteResponse?> DeleteDebitNoteAsync(
        string referenceCode,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Descarga el PDF de una nota débito validada.
    /// </summary>
    Task<FactusInvoicePdfResponse?> DownloadPdfAsync(
        string number,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Descarga el XML de una nota débito validada.
    /// </summary>
    Task<FactusInvoiceXmlResponse?> DownloadXmlAsync(
        string number,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Descarga el XML AttachedDocument de una nota débito validada.
    /// </summary>
    Task<FactusInvoiceXmlResponse?> DownloadAttachedDocumentXmlAsync(
        string number,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene el contenido del correo electrónico de la nota débito.
    /// </summary>
    Task<FactusEmailContentResponse?> GetEmailContentAsync(
        string number,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Envía la nota débito por correo electrónico al cliente.
    /// </summary>
    Task<FactusSendEmailResponse?> SendEmailAsync(
        string number,
        FactusSendEmailRequest request,
        CancellationToken cancellationToken = default);
}
