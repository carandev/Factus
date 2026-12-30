namespace Factus.SDK.Models.Invoices;

/// <summary>
/// Período de facturación para CreateInvoiceRequest.
/// </summary>
public sealed class CreateInvoiceBillingPeriod
{
    /// <summary>
    /// Fecha de inicio (YYYY-MM-DD).
    /// </summary>
    public string StartDate { get; set; } = string.Empty;

    /// <summary>
    /// Hora de inicio (HH:mm:ss).
    /// </summary>
    public string? StartTime { get; set; }

    /// <summary>
    /// Fecha fin (YYYY-MM-DD).
    /// </summary>
    public string EndDate { get; set; } = string.Empty;

    /// <summary>
    /// Hora fin (HH:mm:ss).
    /// </summary>
    public string? EndTime { get; set; }
}