using Factus.SDK.Models.Invoices;

namespace Factus.SDK.Models.NumberingRanges;

/// <summary>Listado paginado de rangos de nómina.</summary>
public sealed class FactusPayrollNumberingRangeListResponse
{
    public string Status { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public FactusPayrollNumberingRangeListData Data { get; set; } = new();
}

public sealed class FactusPayrollNumberingRangeListData
{
    public List<FactusPayrollNumberingRangeData> Data { get; set; } = [];
    public FactusInvoiceListPagination Pagination { get; set; } = new();
}
