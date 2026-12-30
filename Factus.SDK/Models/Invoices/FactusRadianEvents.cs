namespace Factus.SDK.Models.Invoices;

public sealed class FactusRadianEventsResponse
{
    public string Status { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public List<FactusRadianEvent>? Data { get; set; }
}

public sealed class FactusRadianEvent
{
    public string EventType { get; set; } = string.Empty;
    public string EventTypeName { get; set; } = string.Empty;
    public string Date { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public sealed class FactusRadianEventRequest
{
    public string IdentificationDocumentCode { get; set; } = string.Empty;
    public string Identification { get; set; } = string.Empty;
    public string? Dv { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string JobTitle { get; set; } = string.Empty;
    public string OrganizationDepartment { get; set; } = string.Empty;
}

public sealed class FactusRadianEventResponse
{
    public string Status { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public object? Data { get; set; }
}
