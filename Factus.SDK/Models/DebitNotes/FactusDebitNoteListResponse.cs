using Factus.SDK.Models.Invoices;

namespace Factus.SDK.Models.DebitNotes;

public sealed class FactusDebitNoteListResponse
{
    public string Status { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public FactusDebitNoteListData Data { get; set; } = new();
}

public sealed class FactusDebitNoteListData
{
    public List<FactusDebitNoteListItem> Data { get; set; } = [];
    public FactusInvoiceListPagination Pagination { get; set; } = new();
}

public sealed class FactusDebitNoteListItem
{
    /// <summary>
    /// Credencial de la API con la que se creó el documento.
    /// </summary>
    public string? ApiClientName { get; set; }

    /// <summary>
    /// Concepto de corrección.
    /// </summary>
    public FactusCodeName? CorrectionConcept { get; set; }

    public bool SendEmail { get; set; }

    public string Number { get; set; } = string.Empty;
    public string ReferenceCode { get; set; } = string.Empty;
    public FactusCodeName CustomizationId { get; set; } = new();
    public FactusCustomer Customer { get; set; } = new();
    public string Total { get; set; } = string.Empty;
    public Dictionary<string, string>? Errors { get; set; }
    public bool IsValidated { get; set; }
    public string? ValidatedAt { get; set; }
    public string CreatedAt { get; set; } = string.Empty;
}
