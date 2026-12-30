using Factus.SDK.Models.Invoices;

namespace Factus.SDK.Models.CreditNotes;

public sealed class FactusCreditNoteListResponse
{
    public string Status { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public FactusCreditNoteListData Data { get; set; } = new();
}

public sealed class FactusCreditNoteListData
{
    public List<FactusCreditNoteListItem> Data { get; set; } = [];
    public FactusInvoiceListPagination Pagination { get; set; } = new();
}

public sealed class FactusCreditNoteListItem
{
    /// <summary>
    /// Credencial de la API con la que se creó el documento.
    /// </summary>
    public string? ApiClientName { get; set; }

    /// <summary>
    /// Concepto de corrección.
    /// </summary>
    public FactusCodeName? CorrectionConcept { get; set; }

    public FactusCodeName? OperationType { get; set; }

    public bool SendEmail { get; set; }

    public string Number { get; set; } = string.Empty;
    public string ReferenceCode { get; set; } = string.Empty;
    public FactusCustomer Customer { get; set; } = new();
    public string Total { get; set; } = string.Empty;
    public Dictionary<string, string>? Errors { get; set; }
    public bool IsValidated { get; set; }
    public string? ValidatedAt { get; set; }
    public string CreatedAt { get; set; } = string.Empty;
}
