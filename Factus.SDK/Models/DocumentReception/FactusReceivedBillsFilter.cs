namespace Factus.SDK.Models.DocumentReception;

/// <summary>
/// Filtros para listar facturas recibidas.
/// </summary>
public sealed class FactusReceivedBillsFilter
{
    public string? Id { get; set; }
    public string? Number { get; set; }
    public string? IssueDate { get; set; }
    public string? Cufe { get; set; }
    public string? CompanyNit { get; set; }
    public string? CompanyName { get; set; }

    /// <summary>
    /// 1 = facturas sin eventos pendientes, 0 = con eventos pendientes.
    /// </summary>
    public int? CompletedEvents { get; set; }

    public string ToQueryString()
    {
        var parameters = new List<string>();

        if (!string.IsNullOrEmpty(Id))
            parameters.Add($"filter[id]={Uri.EscapeDataString(Id)}");

        if (!string.IsNullOrEmpty(Number))
            parameters.Add($"filter[number]={Uri.EscapeDataString(Number)}");

        if (!string.IsNullOrEmpty(IssueDate))
            parameters.Add($"filter[issue_date]={Uri.EscapeDataString(IssueDate)}");

        if (!string.IsNullOrEmpty(Cufe))
            parameters.Add($"filter[cufe]={Uri.EscapeDataString(Cufe)}");

        if (!string.IsNullOrEmpty(CompanyNit))
            parameters.Add($"filter[company_nit]={Uri.EscapeDataString(CompanyNit)}");

        if (!string.IsNullOrEmpty(CompanyName))
            parameters.Add($"filter[company_name]={Uri.EscapeDataString(CompanyName)}");

        if (CompletedEvents.HasValue)
            parameters.Add($"filter[completed_events]={CompletedEvents.Value}");

        return string.Join("&", parameters);
    }
}
