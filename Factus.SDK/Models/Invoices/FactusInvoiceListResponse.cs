namespace Factus.SDK.Models.Invoices;

public sealed class FactusInvoiceListResponse
{
    public string Status { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public FactusInvoiceListData Data { get; set; } = new();
}

public sealed class FactusInvoiceListData
{
    public List<FactusInvoiceListItem> Data { get; set; } = [];
    public FactusInvoiceListPagination Pagination { get; set; } = new();
}