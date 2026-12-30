namespace Factus.SDK.Contracts;

/// <summary>Todos los clientes del SDK conectados con la misma cuenta de Factus.</summary>
public interface IFactusClient
{
    IFactusInvoiceClient Invoices { get; }
    IFactusCreditNoteClient CreditNotes { get; }
    IFactusDebitNoteClient DebitNotes { get; }
    IFactusSupportDocumentClient SupportDocuments { get; }
    IFactusSupportDocumentAdjustmentNoteClient SupportDocumentAdjustmentNotes { get; }
    IFactusPayrollClient Payrolls { get; }
    IFactusPayrollAdjustmentNoteClient PayrollAdjustmentNotes { get; }
    IFactusDocumentReceptionClient DocumentReception { get; }
    IFactusDocumentClient Documents { get; }
    IFactusNumberingRangeClient NumberingRanges { get; }
    IFactusCompanyClient Company { get; }
    IFactusAcquirerClient Acquirers { get; }
    IFactusSubscriptionClient Subscription { get; }
    IFactusAuthClient Auth { get; }

    /// <summary>Entrega el token vigente de la cuenta. Sirve para comprobar sus credenciales.</summary>
    IFactusTokenProvider Tokens { get; }
}
