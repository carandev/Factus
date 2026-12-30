using Factus.SDK.Models.Invoices;
using Factus.SDK.Models.SupportDocuments;

namespace Factus.SDK.Models.SupportDocumentAdjustmentNotes;

public sealed class FactusAdjustmentNoteListResponse
{
    public string Status { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public FactusAdjustmentNoteListData Data { get; set; } = new();
}

public sealed class FactusAdjustmentNoteListData
{
    public List<FactusAdjustmentNoteListItem> Data { get; set; } = [];
    public FactusInvoiceListPagination Pagination { get; set; } = new();
}

/// <summary>
/// Item de la lista de notas de ajuste.
/// Shape confirmado contra el ejemplo oficial de "listar" (api_client_name, number, reference_code,
/// provider.identification, total, is_validated, created_at).
/// </summary>
public sealed class FactusAdjustmentNoteListItem
{
    public bool SendEmail { get; set; }

    public string? ApiClientName { get; set; }
    public string Number { get; set; } = string.Empty;
    public string ReferenceCode { get; set; } = string.Empty;
    public FactusSupportDocumentProvider Provider { get; set; } = new();
    public string Total { get; set; } = string.Empty;
    public Dictionary<string, string>? Errors { get; set; }
    public bool IsValidated { get; set; }
    public string? ValidatedAt { get; set; }
    public string CreatedAt { get; set; } = string.Empty;
}
