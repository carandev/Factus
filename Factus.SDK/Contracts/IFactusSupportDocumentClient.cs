using Factus.SDK.Models.Invoices;
using Factus.SDK.Models.SupportDocuments;

namespace Factus.SDK.Contracts;

public interface IFactusSupportDocumentClient
{
    /// <summary>
    /// Crea y valida un documento soporte.
    /// </summary>
    Task<FactusSupportDocumentResponse?> CreateSupportDocumentAsync(
        CreateSupportDocumentRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene un documento soporte por su número.
    /// </summary>
    Task<FactusSupportDocumentResponse?> GetSupportDocumentAsync(
        string number,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Lista documentos soporte con filtros y paginación.
    /// </summary>
    Task<FactusSupportDocumentListResponse?> GetSupportDocumentsAsync(
        FactusSupportDocumentListFilter? filter = null,
        int page = 1,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Elimina un documento soporte por su código de referencia.
    /// Solo funciona para documentos NO validados por la DIAN.
    /// </summary>
    Task<FactusInvoiceDeleteResponse?> DeleteSupportDocumentAsync(
        string referenceCode,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Descarga el PDF de un documento soporte validado.
    /// </summary>
    Task<FactusInvoicePdfResponse?> DownloadPdfAsync(
        string number,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Descarga el XML de un documento soporte validado.
    /// </summary>
    Task<FactusInvoiceXmlResponse?> DownloadXmlAsync(
        string number,
        CancellationToken cancellationToken = default);
}
