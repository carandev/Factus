using Factus.SDK.Contracts;

namespace Factus.SDK.Clients;

/// <summary>
/// Pide el HttpClient en cada acceso, así que se puede conservar sin retener conexiones viejas.
/// </summary>
internal sealed class FactusClient(
    Func<HttpClient> http,
    Func<IFactusAuthClient> auth,
    IFactusTokenProvider tokens) : IFactusClient
{
    public IFactusInvoiceClient Invoices => new FactusInvoiceClient(http());
    public IFactusCreditNoteClient CreditNotes => new FactusCreditNoteClient(http());
    public IFactusDebitNoteClient DebitNotes => new FactusDebitNoteClient(http());
    public IFactusSupportDocumentClient SupportDocuments => new FactusSupportDocumentClient(http());
    public IFactusSupportDocumentAdjustmentNoteClient SupportDocumentAdjustmentNotes => new FactusSupportDocumentAdjustmentNoteClient(http());
    public IFactusPayrollClient Payrolls => new FactusPayrollClient(http());
    public IFactusPayrollAdjustmentNoteClient PayrollAdjustmentNotes => new FactusPayrollAdjustmentNoteClient(http());
    public IFactusDocumentReceptionClient DocumentReception => new FactusDocumentReceptionClient(http());
    public IFactusDocumentClient Documents => new FactusDocumentClient(http());
    public IFactusNumberingRangeClient NumberingRanges => new FactusNumberingRangeClient(http());
    public IFactusCompanyClient Company => new FactusCompanyClient(http());
    public IFactusAcquirerClient Acquirers => new FactusAcquirerClient(http());
    public IFactusSubscriptionClient Subscription => new FactusSubscriptionClient(http());
    public IFactusAuthClient Auth => auth();
    public IFactusTokenProvider Tokens => tokens;
}
