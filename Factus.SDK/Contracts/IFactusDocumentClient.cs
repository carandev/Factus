using Factus.SDK.Models.Invoices;

namespace Factus.SDK.Contracts;

public interface IFactusDocumentClient
{
    /// <summary>
    /// Descarga el XML de un documento emitido o recibido por la empresa a partir de su
    /// identificador ante la DIAN (CUFE, CUDE, CUDS o CUNE).
    /// </summary>
    Task<FactusInvoiceXmlResponse?> DownloadXmlAsync(
        string trackId,
        CancellationToken cancellationToken = default);
}
