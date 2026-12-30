using Factus.SDK.Models.Invoices;

namespace Factus.SDK.Models.DocumentReception;

/// <summary>Listado paginado de facturas recibidas de proveedores.</summary>
public sealed class FactusReceivedBillsResponse
{
    public string Status { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public FactusReceivedBillsData Data { get; set; } = new();
}

public sealed class FactusReceivedBillsData
{
    public List<FactusReceivedBill> Data { get; set; } = [];
    public FactusInvoiceListPagination Pagination { get; set; } = new();
}

public sealed class FactusReceivedBillResponse
{
    public string Status { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public FactusReceivedBill? Data { get; set; }
}

/// <summary>Factura recibida de un proveedor.</summary>
public sealed class FactusReceivedBill
{
    public string Id { get; set; } = string.Empty;
    public string Number { get; set; } = string.Empty;

    /// <summary>Fecha de emisión (DD-MM-YYYY).</summary>
    public string? IssueDate { get; set; }

    public string? IssueTime { get; set; }
    public string? Cufe { get; set; }
    public FactusReceivedBillProvider? Provider { get; set; }
    public List<FactusPaymentDetail> PaymentDetails { get; set; } = [];
    public string? Total { get; set; }

    /// <summary>Concepto del reclamo, si la factura fue reclamada. Solo llega en el listado.</summary>
    public FactusCodeName? ClaimConcept { get; set; }

    public bool HasClaim { get; set; }

    /// <summary>Indica si la factura ya es título valor.</summary>
    public bool IsNegotiableInstrument { get; set; }

    /// <summary>Eventos RADIAN emitidos. Solo llegan al consultar la factura.</summary>
    public List<FactusReceivedBillEvent> Events { get; set; } = [];

    public string? CreatedAt { get; set; }
}

public sealed class FactusReceivedBillProvider
{
    public string Nit { get; set; } = string.Empty;
    public string? Dv { get; set; }
    public string Name { get; set; } = string.Empty;
    public FactusCodeName? IdentificationDocument { get; set; }
}

/// <summary>Evento RADIAN de una factura recibida.</summary>
public sealed class FactusReceivedBillEvent
{
    public string Number { get; set; } = string.Empty;
    public string? Cude { get; set; }

    /// <summary>Código del evento, por ejemplo "030" para el acuse de recibo.</summary>
    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;
    public string? EffectiveDate { get; set; }
    public string? EffectiveTime { get; set; }
    public string? PersonIdentification { get; set; }
    public string? PersonNames { get; set; }
}
