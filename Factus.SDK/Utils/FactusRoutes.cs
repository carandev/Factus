namespace Factus.SDK.Utils;

/// <summary>
/// Rutas base de los endpoints de la API Factus.
/// </summary>
public static class FactusRoutes
{
    /// <summary>
    /// Facturas electrónicas.
    /// </summary>
    public const string Bills = "/v2/bills";

    /// <summary>
    /// Notas crédito.
    /// </summary>
    public const string CreditNotes = "/v2/credit-notes";

    /// <summary>
    /// Rángos de numeración.
    /// </summary>
    public const string NumberingRanges = "/v2/numbering-ranges";

    /// <summary>
    /// Empresas.
    /// </summary>
    public const string Companies = "/v2/companies";

    /// <summary>
    /// Adquirientes/Clientes.
    /// </summary>
    public const string Customers = "/v2/customers";

    /// <summary>
    /// Destruir/Eliminar una factura por reference_code.
    /// </summary>
    public const string BillsImport = "/v2/bills/import";
    public const string Documents = "/v2/documents";
    public const string BillsDestroy = "/v2/bills/destroy/reference";

    /// <summary>
    /// Eliminar una nota crédito no validada por reference_code.
    /// A diferencia de <see cref="BillsDestroy"/>, esta ruta no tiene el segmento "destroy".
    /// </summary>
    public const string CreditNotesDestroy = "/v2/credit-notes/reference";

    /// <summary>
    /// Notas débito.
    /// </summary>
    public const string DebitNotes = "/v2/debit-notes";

    /// <summary>
    /// Eliminar una nota débito no validada por reference_code.
    /// Mismo patrón que <see cref="CreditNotesDestroy"/>: sin el segmento "destroy".
    /// </summary>
    public const string DebitNotesDestroy = "/v2/debit-notes/reference";

    /// <summary>
    /// Rangos de numeración asociados al software (reportados por la DIAN).
    /// </summary>
    public const string NumberingRangesAssociated = "/v2/numbering-ranges/dian";

    /// <summary>
    /// Rangos de numeración de nómina electrónica.
    /// A diferencia de <see cref="NumberingRanges"/>, no tiene endpoint de "rangos asociados al software".
    /// </summary>
    public const string PayrollNumberingRanges = "/v2/numbering-ranges/payrolls";

    /// <summary>
    /// Documentos soporte.
    /// </summary>
    public const string SupportDocuments = "/v2/support-documents";

    /// <summary>
    /// Eliminar un documento soporte no validado por reference_code.
    /// Mismo patrón que <see cref="CreditNotesDestroy"/>: sin el segmento "destroy".
    /// </summary>
    public const string SupportDocumentsDestroy = "/v2/support-documents/reference";

    /// <summary>
    /// Notas de ajuste a documentos soporte.
    /// </summary>
    public const string AdjustmentNotes = "/v2/adjustment-notes";

    /// <summary>
    /// Eliminar una nota de ajuste no validada por reference_code.
    /// La documentación de Factus la publica en <c>/v1/</c>, pero la API responde que esa versión no está
    /// disponible: se usa <c>/v2/</c>, como en los demás documentos.
    /// </summary>
    public const string AdjustmentNotesDestroy = "/v2/adjustment-notes/reference";

    /// <summary>
    /// Nómina electrónica.
    /// </summary>
    public const string Payrolls = "/v2/payrolls";

    /// <summary>
    /// Eliminar una nómina electrónica no validada por reference_code.
    /// Mismo patrón que <see cref="SupportDocumentsDestroy"/>: sin el segmento "destroy".
    /// </summary>
    public const string PayrollsDestroy = "/v2/payrolls/reference";

    /// <summary>
    /// Notas de ajuste a nómina electrónica.
    /// </summary>
    public const string AdjustmentPayrolls = "/v2/adjustment-payrolls";

    /// <summary>
    /// Eliminar una nota de ajuste a nómina no validada por reference_code.
    /// Mismo patrón que <see cref="PayrollsDestroy"/>: sin el segmento "destroy".
    /// </summary>
    public const string AdjustmentPayrollsDestroy = "/v2/adjustment-payrolls/reference";

    /// <summary>
    /// Consultar datos de un adquiriente/cliente ante la DIAN por identificación.
    /// Nota: la URL documentada en la página de Factus (/informacion-adquirientes/obtener-datos-adquiriente/)
    /// es solo el slug de la doc, no la ruta real de la API — confirmada aquí contra el ejemplo de sandbox.
    /// </summary>
    public const string DianAcquirer = "/v2/dian/acquirer";

    /// <summary>
    /// Cargar una factura electrónica recibida de un proveedor (recepción RADIAN).
    /// </summary>
    public const string ReceptionsUpload = "/v2/receptions/upload";

    /// <summary>
    /// Listar/ver facturas recibidas y emitir eventos RADIAN sobre ellas.
    /// </summary>
    public const string ReceptionsBills = "/v2/receptions/bills";

    /// <summary>
    /// Consultar el estado y detalles de la suscripción activa.
    /// </summary>
    public const string Subscriptions = "/v2/subscriptions";

}