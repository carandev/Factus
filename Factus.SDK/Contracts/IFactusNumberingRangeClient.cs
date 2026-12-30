using Factus.SDK.Models.Invoices;
using Factus.SDK.Models.NumberingRanges;

namespace Factus.SDK.Contracts;

/// <summary>
/// Cliente para rangos de numeración de facturación y de nómina electrónica.
/// </summary>
public interface IFactusNumberingRangeClient
{
    /// <summary>
    /// Crea un rango de numeración de facturación.
    /// </summary>
    Task<FactusNumberingRangeResponse?> CreateInvoiceRangeAsync(
        CreateNumberingRangeRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Elimina un rango de numeración de facturación por su id.
    /// </summary>
    Task<FactusInvoiceDeleteResponse?> DeleteInvoiceRangeAsync(
        string rangeId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene un rango de numeración de facturación por su id.
    /// </summary>
    Task<FactusNumberingRangeResponse?> GetInvoiceRangeAsync(
        string rangeId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Lista rangos de numeración de facturación con filtros.
    /// </summary>
    Task<FactusNumberingRangeListResponse?> GetInvoiceRangesAsync(
        FactusNumberingRangeListFilter? filter = null,
        int page = 1,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Lista los rangos de numeración de facturación reportados por la DIAN como asociados al software.
    /// </summary>
    Task<FactusSoftwareNumberingRangeListResponse?> GetSoftwareAssociatedRangesAsync(
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Cambia el estado (activo/inactivo) de un rango de numeración de facturación.
    /// </summary>
    Task<FactusNumberingRangeResponse?> ToggleInvoiceRangeStatusAsync(
        string rangeId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Actualiza el consecutivo actual de un rango de numeración de facturación.
    /// </summary>
    Task<FactusNumberingRangeResponse?> UpdateInvoiceRangeConsecutiveAsync(
        string rangeId,
        UpdateNumberingRangeConsecutiveRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Crea un rango de numeración de nómina electrónica.
    /// </summary>
    Task<FactusPayrollNumberingRangeResponse?> CreatePayrollRangeAsync(
        CreatePayrollNumberingRangeRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Elimina un rango de numeración de nómina por su id.
    /// </summary>
    Task<FactusInvoiceDeleteResponse?> DeletePayrollRangeAsync(
        string rangeId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene un rango de numeración de nómina por su id.
    /// </summary>
    Task<FactusPayrollNumberingRangeResponse?> GetPayrollRangeAsync(
        string rangeId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Lista rangos de numeración de nómina con filtros y paginación.
    /// </summary>
    Task<FactusPayrollNumberingRangeListResponse?> GetPayrollRangesAsync(
        FactusPayrollNumberingRangeListFilter? filter = null,
        int page = 1,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Cambia el estado (activo/inactivo) de un rango de numeración de nómina.
    /// </summary>
    Task<FactusPayrollNumberingRangeResponse?> TogglePayrollRangeStatusAsync(
        string rangeId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Actualiza el consecutivo actual de un rango de numeración de nómina.
    /// </summary>
    Task<FactusPayrollNumberingRangeResponse?> UpdatePayrollRangeConsecutiveAsync(
        string rangeId,
        UpdateNumberingRangeConsecutiveRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Restaura un rango de facturación eliminado. Factus solo devuelve un mensaje de confirmación.
    /// </summary>
    Task<FactusInvoiceDeleteResponse?> RestoreInvoiceRangeAsync(
        string rangeId,
        CancellationToken cancellationToken = default);
}
