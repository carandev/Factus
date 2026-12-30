using Factus.SDK.Models.Invoices;

namespace Factus.SDK.Models.NumberingRanges;

/// <summary>Listado paginado de rangos de facturación.</summary>
public sealed class FactusNumberingRangeListResponse
{
    public string Status { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public FactusNumberingRangeListData Data { get; set; } = new();
}

public sealed class FactusNumberingRangeListData
{
    public List<FactusNumberingRangeData> Data { get; set; } = [];
    public FactusInvoiceListPagination Pagination { get; set; } = new();
}
