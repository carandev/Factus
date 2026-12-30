namespace Factus.SDK.Models.Invoices;

public sealed class FactusInvoiceListPagination
{
    public int Total { get; set; }
    public int PerPage { get; set; }
    public int CurrentPage { get; set; }
    public int LastPage { get; set; }
    public int? From { get; set; }
    public int? To { get; set; }
    public List<FactusPaginationLink> Links { get; set; } = [];
}