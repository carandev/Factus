using Factus.SDK.Models.Invoices;
using Factus.SDK.Models.SupportDocumentAdjustmentNotes;

namespace Factus.SDK.Contracts;

public interface IFactusSupportDocumentAdjustmentNoteClient
{
    /// <summary>
    /// Crea y valida una nota de ajuste a un documento soporte.
    /// </summary>
    Task<FactusAdjustmentNoteResponse?> CreateAdjustmentNoteAsync(
        CreateAdjustmentNoteRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene una nota de ajuste por su número.
    /// </summary>
    Task<FactusAdjustmentNoteResponse?> GetAdjustmentNoteAsync(
        string number,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Lista notas de ajuste con filtros y paginación.
    /// </summary>
    Task<FactusAdjustmentNoteListResponse?> GetAdjustmentNotesAsync(
        FactusAdjustmentNoteListFilter? filter = null,
        int page = 1,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Elimina una nota de ajuste por su código de referencia.
    /// Solo funciona para notas NO validadas por la DIAN.
    /// </summary>
    Task<FactusInvoiceDeleteResponse?> DeleteAdjustmentNoteAsync(
        string referenceCode,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Descarga el PDF de una nota de ajuste validada.
    /// </summary>
    Task<FactusInvoicePdfResponse?> DownloadPdfAsync(
        string number,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Descarga el XML de una nota de ajuste validada.
    /// </summary>
    Task<FactusInvoiceXmlResponse?> DownloadXmlAsync(
        string number,
        CancellationToken cancellationToken = default);
}
