using Factus.SDK.Models.Invoices;

namespace Factus.SDK.Models.SupportDocuments;

public sealed class FactusSupportDocumentListResponse
{
    public string Status { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public FactusSupportDocumentListData Data { get; set; } = new();
}

public sealed class FactusSupportDocumentListData
{
    public List<FactusSupportDocumentListItem> Data { get; set; } = [];
    public FactusInvoiceListPagination Pagination { get; set; } = new();
}

public sealed class FactusSupportDocumentListItem
{
    /// <summary>
    /// Credencial de la API con la que se creó el documento.
    /// </summary>
    public string? ApiClientName { get; set; }

    public bool SendEmail { get; set; }

    public List<FactusDocumentReference> AdjustmentNotes { get; set; } = [];

    public string Number { get; set; } = string.Empty;
    public string ReferenceCode { get; set; } = string.Empty;
    public FactusSupportDocumentProvider Provider { get; set; } = new();
    public string Total { get; set; } = string.Empty;
    public Dictionary<string, string>? Errors { get; set; }
    public bool IsValidated { get; set; }
    public string? ValidatedAt { get; set; }
    public string CreatedAt { get; set; } = string.Empty;
}
