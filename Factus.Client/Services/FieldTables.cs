namespace Factus.Client.Services;

/// <summary>Relaciona cada campo del SDK con su tabla de códigos oficial.</summary>
public static class FieldTables
{
    private const string PayrollIds = "Códigos de tipos de identificación para nómina · nómina";
    private const string SupportIds = "Códigos de tipos de documentos de identidad para Documentos Soporte y Notas de ajuste";
    private const string HealthIds = "Documentos de identificacion para sector salud";

    // Se busca primero "Clase.Propiedad" y después "Propiedad".
    private static readonly Dictionary<string, string> Tables = new()
    {
        ["CreateInvoiceRequest.Document"] = "Códigos de tipos de documentos para la factura",
        ["OperationType"] = "Códigos de tipos de operación",
        ["CreateCreditNoteRequest.CorrectionConceptCode"] = "Códigos de corrección (notas crédito)",
        ["CreateCreditNoteRequest.CustomizationId"] = "Códigos de tipos de operación (notas crédito)",
        ["CreateDebitNoteRequest.CorrectionConceptCode"] = "Códigos de corrección (notas débito)",
        ["CreateDebitNoteRequest.CustomizationId"] = "Códigos de tipos de operación (notas débito)",
        ["CreateAdjustmentNoteRequest.CorrectionConceptCode"] = "Motivos para la generación de Notas de Ajuste",
        ["StandardCode"] = "Códigos de estándar de identificación del producto",
        ["ClaimConceptCode"] = "Códigos de conceptos de reclamo",
        ["IdentificationDocumentCode"] = "Códigos de tipos de documentos de identidad",
        ["CreatePayrollWorker.IdentificationDocumentCode"] = PayrollIds,
        ["CreateSupportDocumentProvider.IdentificationDocumentCode"] = SupportIds,
        ["FactusBeneficiary.IdentificationDocumentCode"] = HealthIds,
        ["TributeCode"] = "Códigos de tributos clientes",
        ["CreateInvoiceItemTax.Code"] = "Códigos de impuestos",
        ["CreateInvoiceItemWithholdingTax.Code"] = "Códigos de retenciones",
        ["ReferencePriceType"] = "Códigos para precios de referencia (Muestras Comerciales)",
        ["LegalOrganizationCode"] = "Código de tipos de organizaciones",
        ["PaymentMethodCode"] = "Códigos de métodos de pago",
        ["PaymentForm"] = "Códigos de formas de pago",
        ["CreateNumberingRangeRequest.Document"] = "Códigos de tipos de documento para los rangos de numeración",
        ["FactusNumberingRangeListFilter.Document"] = "Códigos de tipos de documento para los rangos de numeración",
        ["CreatePayrollNumberingRangeRequest.Document"] = "Códigos de tipos de documento para los rangos de numeración nómina",
        ["ConceptType"] = "Códigos de los recargos y descuentos",
        ["CoverageCode"] = "Planes de cobertura en salud",
        ["FactusHealth.PaymentMethodCode"] = "Metodos de pago en salud",
        ["WithoutContractCode"] = "Causales de factura sin contrato",
        ["CreateInvoicePrepaymentDetail.ConceptCode"] = "Conceptos de anticipo o recaudo previo en salud",
        ["PayrollPeriodCode"] = "Códigos de periodos de nómina · nómina",
        ["AccountType"] = "Códigos de tipos de cuenta · nómina",
        ["WorkerTypeCode"] = "Códigos de tipos de trabajador · nómina",
        ["WorkerSubtype"] = "Códigos de subtipos de trabajadores · nómina",
        ["ContractType"] = "Códigos de tipos de contratos · nómina",
    };

    // Las clases de devengos y deducciones se comparten: el código depende del concepto que las contiene.
    private static readonly Dictionary<string, string> PayrollConceptTables = new()
    {
        ["SeveranceFund"] = "Códigos de tipos de cesantías · nómina",
        ["ServiceBonus"] = "Códigos de tipos de primas · nómina",
        ["Bonuses"] = "Códigos de tipos de bonificaciones · nómina",
        ["SalaryBonus"] = "Códigos de tipos de bonosEPCTV · nómina",
        ["TransportationAllowance"] = "Códigos de tipos de auxilios de transporte · nómina",
        ["Compensation"] = "Códigos de tipos de compensaciones · nómina",
        ["OtherConcepts"] = "Códigos de tipos de conceptos · nómina",
        ["Leave"] = "Códigos de tipos de licencia · nómina",
        ["Vacation"] = "Códigos de tipos de vacaciones · nómina",
        ["Incapacity"] = "Códigos de tipos de incapacidades · nómina",
        ["Allowances"] = "Códigos de tipos de auxilio · nómina",
        ["Overtime"] = "Códigos de tipos de horas extra o recargos · nómina",
        ["PensionSolidarityFund"] = "Códigos de tipos de fondos de seguridad pensional · nómina",
        ["Sanctions"] = "Códigos de tipos de sanciones · nómina",
    };

    /// <summary>Códigos de evento RADIAN, para los parámetros "eventType".</summary>
    public const string Events = "Códigos de eventos";

    public static IEnumerable<string> TableNames => Tables.Values.Concat(PayrollConceptTables.Values).Append(Events).Distinct();

    public static string? Find(string declaringType, string property, string? parentProperty)
    {
        if (property is "AccrualTypeCode" or "DeductionTypeCode")
            return parentProperty is null ? null : PayrollConceptTables.GetValueOrDefault(parentProperty);

        return Tables.GetValueOrDefault($"{declaringType}.{property}") ?? Tables.GetValueOrDefault(property);
    }
}
