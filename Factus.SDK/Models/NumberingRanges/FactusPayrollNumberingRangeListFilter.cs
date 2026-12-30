namespace Factus.SDK.Models.NumberingRanges;

public sealed class FactusPayrollNumberingRangeListFilter
{
    public string? Code { get; set; }

    public bool? IsEnabled { get; set; }

    public string ToQueryString()
    {
        var parameters = new List<string>();

        if (!string.IsNullOrEmpty(Code))
            parameters.Add($"filter[code]={Uri.EscapeDataString(Code)}");

        if (IsEnabled.HasValue)
            parameters.Add($"filter[is_enabled]={(IsEnabled.Value ? "true" : "false")}");

        return string.Join("&", parameters);
    }
}
