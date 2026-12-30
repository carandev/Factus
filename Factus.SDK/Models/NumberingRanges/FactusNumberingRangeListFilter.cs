namespace Factus.SDK.Models.NumberingRanges;

public sealed class FactusNumberingRangeListFilter
{
    public string? Id { get; set; }

    public string? Document { get; set; }

    public string? ResolutionNumber { get; set; }

    public string? TechnicalKey { get; set; }

    public bool? IsActive { get; set; }

    public string ToQueryString()
    {
        var parameters = new List<string>();

        if (!string.IsNullOrEmpty(Id))
            parameters.Add($"filter[id]={Uri.EscapeDataString(Id)}");

        if (!string.IsNullOrEmpty(Document))
            parameters.Add($"filter[document]={Uri.EscapeDataString(Document)}");

        if (!string.IsNullOrEmpty(ResolutionNumber))
            parameters.Add($"filter[resolution_number]={Uri.EscapeDataString(ResolutionNumber)}");

        if (!string.IsNullOrEmpty(TechnicalKey))
            parameters.Add($"filter[technical_key]={Uri.EscapeDataString(TechnicalKey)}");

        if (IsActive.HasValue)
            parameters.Add($"filter[is_active]={(IsActive.Value ? 1 : 0)}");

        return string.Join("&", parameters);
    }
}
