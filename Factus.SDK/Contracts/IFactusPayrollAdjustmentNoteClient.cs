using Factus.SDK.Models.Invoices;
using Factus.SDK.Models.PayrollAdjustmentNotes;

namespace Factus.SDK.Contracts;

/// <summary>
/// Expone acceso tipado a las notas de ajuste a nómina electrónica.
/// A diferencia de nómina, no tiene descarga de PDF.
/// </summary>
public interface IFactusPayrollAdjustmentNoteClient
{
    /// <summary>
    /// Crea una nota de ajuste a nómina electrónica.
    /// </summary>
    Task<FactusPayrollAdjustmentNoteResponse?> CreateAsync(
        CreatePayrollAdjustmentNoteRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene una nota de ajuste a nómina por su número.
    /// </summary>
    Task<FactusPayrollAdjustmentNoteResponse?> GetAsync(
        string number,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Lista notas de ajuste a nómina con filtros y paginación.
    /// </summary>
    Task<FactusPayrollAdjustmentNoteListResponse?> GetListAsync(
        FactusPayrollAdjustmentNoteListFilter? filter = null,
        int page = 1,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Elimina una nota de ajuste a nómina por su código de referencia.
    /// Solo funciona para notas NO validadas por la DIAN.
    /// </summary>
    Task<FactusInvoiceDeleteResponse?> DeleteAsync(
        string referenceCode,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Descarga el XML de una nota de ajuste a nómina validada.
    /// </summary>
    Task<FactusInvoiceXmlResponse?> DownloadXmlAsync(
        string number,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Descarga el PDF de una nota de ajuste a nómina.
    /// </summary>
    Task<FactusInvoicePdfResponse?> DownloadPdfAsync(
        string number,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Descarga el XML Application Response de una nota de ajuste a nómina.
    /// </summary>
    Task<FactusInvoiceXmlResponse?> DownloadApplicationResponseAsync(
        string number,
        CancellationToken cancellationToken = default);
}
