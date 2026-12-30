namespace Factus.SDK.Models.Invoices;

/// <summary>
/// Período de facturación devuelto por Factus.
/// </summary>
public sealed class FactusInvoiceBillingPeriod
{
    /// <summary>
    /// Fecha de inicio (<c>DD-MM-YYYY</c>).
    /// </summary>
    public string? StartDate { get; set; }

    /// <summary>
    /// Hora de inicio (<c>HH:mm:ss</c>).
    /// </summary>
    public string? StartTime { get; set; }

    /// <summary>
    /// Fecha de fin (<c>DD-MM-YYYY</c>).
    /// </summary>
    public string? EndDate { get; set; }

    /// <summary>
    /// Hora de fin (<c>HH:mm:ss</c>).
    /// </summary>
    public string? EndTime { get; set; }
}
