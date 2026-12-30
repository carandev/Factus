using Factus.SDK.Models.Invoices;
using Factus.SDK.Models.Payrolls;

namespace Factus.SDK.Contracts;

/// <summary>
/// Expone acceso tipado a la nómina electrónica (documentos regulares; no incluye notas de
/// ajuste de nómina, fuera de alcance).
/// </summary>
public interface IFactusPayrollClient
{
    /// <summary>
    /// Crea una nómina electrónica.
    /// </summary>
    Task<FactusPayrollResponse?> CreatePayrollAsync(
        CreatePayrollRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene una nómina electrónica por su número.
    /// </summary>
    Task<FactusPayrollResponse?> GetPayrollAsync(
        string number,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Lista nóminas electrónicas con filtros y paginación.
    /// </summary>
    Task<FactusPayrollListResponse?> GetPayrollsAsync(
        FactusPayrollListFilter? filter = null,
        int page = 1,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Elimina una nómina electrónica por su código de referencia.
    /// Solo funciona para documentos NO validados por la DIAN.
    /// </summary>
    Task<FactusInvoiceDeleteResponse?> DeletePayrollAsync(
        string referenceCode,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Descarga el PDF de una nómina electrónica validada.
    /// </summary>
    Task<FactusInvoicePdfResponse?> DownloadPdfAsync(
        string number,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Descarga el XML de una nómina electrónica validada.
    /// </summary>
    Task<FactusInvoiceXmlResponse?> DownloadXmlAsync(
        string number,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Descarga el XML Application Response de una nómina electrónica.
    /// </summary>
    Task<FactusInvoiceXmlResponse?> DownloadApplicationResponseAsync(
        string number,
        CancellationToken cancellationToken = default);
}
