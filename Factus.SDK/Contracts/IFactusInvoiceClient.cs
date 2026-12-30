using Factus.SDK.Models.Invoices;

namespace Factus.SDK.Contracts;

public interface IFactusInvoiceClient
{
    /// <summary>
    /// Crea y valida una factura electrónica.
    /// </summary>
    Task<FactusInvoiceResponse?> CreateInvoiceAsync(
        CreateInvoiceRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene una factura por su número.
    /// </summary>
    Task<FactusInvoiceResponse?> GetInvoiceAsync(
        string number,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Lista facturas con filtros y paginación.
    /// </summary>
    Task<FactusInvoiceListResponse?> GetInvoicesAsync(
        FactusInvoiceListFilter? filter = null,
        int page = 1,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Elimina una factura por su código de referencia.
    /// Solo funciona para facturas NO validadas por la DIAN.
    /// </summary>
    Task<FactusInvoiceDeleteResponse?> DeleteInvoiceAsync(
        string referenceCode,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Descarga el PDF de una factura validada.
    /// Retorna el contenido en Base64 y nombre del archivo.
    /// </summary>
    Task<FactusInvoicePdfResponse?> DownloadPdfAsync(
        string number,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Descarga el XML de una factura validada.
    /// Retorna el contenido en Base64 y nombre del archivo.
    /// </summary>
    Task<FactusInvoiceXmlResponse?> DownloadXmlAsync(
        string number,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Envía la factura por correo electrónico al cliente.
    /// </summary>
    Task<FactusSendEmailResponse?> SendEmailAsync(
        string number,
        FactusSendEmailRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Descarga el XML AttachedDocument de una factura validada.
    /// </summary>
    Task<FactusInvoiceXmlResponse?> DownloadAttachedDocumentXmlAsync(
        string number,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene el contenido del correo electrónico de la factura.
    /// </summary>
    Task<FactusEmailContentResponse?> GetEmailContentAsync(
        string number,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Lista los eventos RADIAN de una factura.
    /// </summary>
    Task<FactusRadianEventsResponse?> GetRadianEventsAsync(
        string number,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Emite un evento RADIAN sobre una factura (ej: aceptación tácita).
    /// </summary>
    Task<FactusRadianEventResponse?> EmitRadianEventAsync(
        string number,
        string eventType,
        FactusRadianEventRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Registra en Factus una factura ya validada por la DIAN desde otro proveedor. No emite ningún documento nuevo.
    /// </summary>
    Task<FactusInvoiceResponse?> ImportInvoiceAsync(
        ImportInvoiceRequest request,
        CancellationToken cancellationToken = default);
}
