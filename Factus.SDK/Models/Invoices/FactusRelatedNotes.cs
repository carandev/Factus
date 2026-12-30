namespace Factus.SDK.Models.Invoices;

public sealed class FactusRelatedNotes
{
    public List<FactusRelatedNote> CreditNotes { get; set; } = [];
    public List<FactusRelatedNote> DebitNotes { get; set; } = [];
}

/// <summary>Nota hecha a un documento. En los listados solo llegan el ID y el número.</summary>
public sealed class FactusRelatedNote
{
    public string? Id { get; set; }
    public string Number { get; set; } = string.Empty;
    public string? Validated { get; set; }
    public string? NoteUrl { get; set; }
}

/// <summary>Referencia a otro documento.</summary>
public sealed class FactusDocumentReference
{
    public string ReferenceCode { get; set; } = string.Empty;
    public string Number { get; set; } = string.Empty;
}

/// <summary>Factura a la que se refiere una nota.</summary>
public sealed class FactusBillReference
{
    public string ReferenceCode { get; set; } = string.Empty;
    public string Number { get; set; } = string.Empty;
    public string Cufe { get; set; } = string.Empty;
}
