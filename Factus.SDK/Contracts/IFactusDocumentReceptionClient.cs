using Factus.SDK.Models.DocumentReception;

namespace Factus.SDK.Contracts;

public interface IFactusDocumentReceptionClient
{
    /// <summary>
    /// Carga una factura electrónica recibida de un proveedor, identificada por su CUFE.
    /// </summary>
    Task<FactusReceptionUploadResponse?> UploadReceivedBillAsync(
        FactusReceptionUploadRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Lista las facturas recibidas, con filtros opcionales.
    /// </summary>
    Task<FactusReceivedBillsResponse?> GetReceivedBillsAsync(
        FactusReceivedBillsFilter? filter = null,
        int page = 1,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Emite un evento RADIAN (aceptación/rechazo/etc.) sobre una factura recibida.
    /// Códigos: 030 acuse de recibo, 031 reclamo, 032 recibo del bien/servicio,
    /// 033 aceptación expresa, 034 aceptación tácita.
    /// </summary>
    Task<FactusReceptionEventResponse?> EmitReceptionEventAsync(
        string billId,
        string eventType,
        FactusReceptionEventRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene una factura recibida por su ID.
    /// </summary>
    Task<FactusReceivedBillResponse?> GetReceivedBillAsync(
        string billId,
        CancellationToken cancellationToken = default);
}
