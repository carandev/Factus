using Factus.SDK.Contracts;

namespace Factus.Client.Services;

/// <summary>Todas las operaciones del SDK, organizadas como el menú de la aplicación.</summary>
public static class Catalog
{
    public static IReadOnlyList<ModuleGroup> Groups { get; } =
    [
        new("Ventas",
        [
            Build<IFactusInvoiceClient>("facturas", "Facturas", "Crea, valida y consulta facturas electrónicas de venta.",
                Query("GetInvoicesAsync", "listar", "Listar"),
                Create("CreateInvoiceAsync", "crear", "Crear", "factura"),
                Query("GetInvoiceAsync", "ver", "Ver"),
                Query("DownloadPdfAsync", "pdf", "PDF"),
                Query("DownloadXmlAsync", "xml", "XML"),
                Query("DownloadAttachedDocumentXmlAsync", "attached-document", "AttachedDocument"),
                Query("GetEmailContentAsync", "correo", "Contenido del correo"),
                Act("SendEmailAsync", "enviar-correo", "Enviar correo"),
                Query("GetRadianEventsAsync", "eventos", "Eventos RADIAN"),
                Act("EmitRadianEventAsync", "emitir-evento", "Emitir evento"),
                Create("ImportInvoiceAsync", "importar", "Importar", "importar"),
                Delete("DeleteInvoiceAsync")),
            Build<IFactusCreditNoteClient>("notas-credito", "Notas crédito", "Corrige o anula facturas.",
                Query("GetCreditNotesAsync", "listar", "Listar"),
                Create("CreateCreditNoteAsync", "crear", "Crear", "nota-credito"),
                Query("GetCreditNoteAsync", "ver", "Ver"),
                Query("DownloadPdfAsync", "pdf", "PDF"),
                Query("DownloadXmlAsync", "xml", "XML"),
                Query("DownloadAttachedDocumentXmlAsync", "attached-document", "AttachedDocument"),
                Query("GetEmailContentAsync", "correo", "Contenido del correo"),
                Act("SendEmailAsync", "enviar-correo", "Enviar correo"),
                Delete("DeleteCreditNoteAsync")),
            Build<IFactusDebitNoteClient>("notas-debito", "Notas débito", "Aumenta el valor de una factura emitida.",
                Query("GetDebitNotesAsync", "listar", "Listar"),
                Create("CreateDebitNoteAsync", "crear", "Crear", "nota-debito"),
                Query("GetDebitNoteAsync", "ver", "Ver"),
                Query("DownloadPdfAsync", "pdf", "PDF"),
                Query("DownloadXmlAsync", "xml", "XML"),
                Query("DownloadAttachedDocumentXmlAsync", "attached-document", "AttachedDocument"),
                Query("GetEmailContentAsync", "correo", "Contenido del correo"),
                Act("SendEmailAsync", "enviar-correo", "Enviar correo"),
                Delete("DeleteDebitNoteAsync")),
        ]),
        new("Compras",
        [
            Build<IFactusSupportDocumentClient>("documentos-soporte", "Documentos soporte", "Compras a proveedores no obligados a facturar.",
                Query("GetSupportDocumentsAsync", "listar", "Listar"),
                Create("CreateSupportDocumentAsync", "crear", "Crear", "documento-soporte"),
                Query("GetSupportDocumentAsync", "ver", "Ver"),
                Query("DownloadPdfAsync", "pdf", "PDF"),
                Query("DownloadXmlAsync", "xml", "XML"),
                Delete("DeleteSupportDocumentAsync")),
            Build<IFactusSupportDocumentAdjustmentNoteClient>("notas-ajuste-soporte", "Ajustes a soporte", "Notas de ajuste a documentos soporte.",
                Query("GetAdjustmentNotesAsync", "listar", "Listar"),
                Create("CreateAdjustmentNoteAsync", "crear", "Crear", "nota-ajuste-soporte"),
                Query("GetAdjustmentNoteAsync", "ver", "Ver"),
                Query("DownloadPdfAsync", "pdf", "PDF"),
                Query("DownloadXmlAsync", "xml", "XML"),
                Delete("DeleteAdjustmentNoteAsync")),
            Build<IFactusDocumentReceptionClient>("recepcion", "Recepción RADIAN", "Facturas recibidas de proveedores y sus eventos.",
                Query("GetReceivedBillsAsync", "listar", "Listar"),
                Act("UploadReceivedBillAsync", "cargar", "Cargar factura"),
                Query("GetReceivedBillAsync", "ver", "Ver"),
                Act("EmitReceptionEventAsync", "emitir-evento", "Emitir evento")),
        ]),
        new("Nómina",
        [
            Build<IFactusPayrollClient>("nominas", "Nómina electrónica", "Reporta la nómina mensual de cada trabajador.",
                Query("GetPayrollsAsync", "listar", "Listar"),
                Create("CreatePayrollAsync", "crear", "Crear", "nomina"),
                Query("GetPayrollAsync", "ver", "Ver"),
                Query("DownloadPdfAsync", "pdf", "PDF"),
                Query("DownloadXmlAsync", "xml", "XML"),
                Query("DownloadApplicationResponseAsync", "application-response", "Application Response"),
                Delete("DeletePayrollAsync")),
            Build<IFactusPayrollAdjustmentNoteClient>("ajustes-nomina", "Ajustes a nómina", "Eliminación de nóminas ya reportadas.",
                Query("GetListAsync", "listar", "Listar"),
                Create("CreateAsync", "crear", "Crear", "nota-ajuste-nomina"),
                Query("GetAsync", "ver", "Ver"),
                Query("DownloadPdfAsync", "pdf", "PDF"),
                Query("DownloadXmlAsync", "xml", "XML"),
                Query("DownloadApplicationResponseAsync", "application-response", "Application Response"),
                Delete("DeleteAsync")),
        ]),
        new("Configuración",
        [
            Build<IFactusNumberingRangeClient>("rangos", "Rangos de facturación", "Numeración autorizada para facturas, notas y documentos soporte.",
                Query("GetInvoiceRangesAsync", "listar", "Listar"),
                Create("CreateInvoiceRangeAsync", "crear", "Crear"),
                Query("GetInvoiceRangeAsync", "ver", "Ver"),
                Query("GetSoftwareAssociatedRangesAsync", "software", "Asociados al software"),
                Act("ToggleInvoiceRangeStatusAsync", "cambiar-estado", "Cambiar estado"),
                Act("UpdateInvoiceRangeConsecutiveAsync", "consecutivo", "Actualizar consecutivo"),
                Act("RestoreInvoiceRangeAsync", "restaurar", "Restaurar"),
                Delete("DeleteInvoiceRangeAsync")),
            Build<IFactusNumberingRangeClient>("rangos-nomina", "Rangos de nómina", "Numeración para nóminas y sus ajustes.",
                Query("GetPayrollRangesAsync", "listar", "Listar"),
                Create("CreatePayrollRangeAsync", "crear", "Crear"),
                Query("GetPayrollRangeAsync", "ver", "Ver"),
                Act("TogglePayrollRangeStatusAsync", "cambiar-estado", "Cambiar estado"),
                Act("UpdatePayrollRangeConsecutiveAsync", "consecutivo", "Actualizar consecutivo"),
                Delete("DeletePayrollRangeAsync")),
            Build<IFactusCompanyClient>("empresa", "Empresa", "Datos y logo de la empresa emisora.",
                Query("GetCompanyAsync", "ver", "Ver"),
                Act("UpdateCompanyAsync", "actualizar", "Actualizar", "GetCompanyAsync"),
                Act("UpdateLogoAsync", "logo", "Actualizar logo")),
            Build<IFactusSubscriptionClient>("suscripcion", "Suscripción", "Estado de la suscripción a Factus.",
                Query("GetSubscriptionAsync", "ver", "Ver")),
        ]),
        new("Consultas",
        [
            Build<IFactusAcquirerClient>("adquirientes", "Adquirientes", "Nombre y correo registrados en la DIAN.",
                Query("GetAcquirerAsync", "consultar", "Consultar")),
            Build<IFactusDocumentClient>("documentos", "Documentos DIAN", "XML de cualquier documento por CUFE, CUDE, CUDS o CUNE.",
                Query("DownloadXmlAsync", "xml", "Descargar XML")),
            Build<IFactusAuthClient>("autenticacion", "Autenticación", "Obtiene y renueva el token de acceso.",
                Act("AuthenticateAsync", "token", "Obtener token"),
                Act("RefreshTokenAsync", "renovar", "Renovar token")),
        ]),
    ];

    public static IReadOnlyList<Operation> Operations { get; } =
        [.. Groups.SelectMany(g => g.Modules).SelectMany(m => m.Operations)];

    public static ApiModule? FindModule(string? slug) =>
        Groups.SelectMany(g => g.Modules).FirstOrDefault(m => m.Slug == slug);

    private sealed record Entry(string Method, string Slug, string Title, OperationKind Kind, string? Examples = null, string? PrefillWith = null);

    private static ApiModule Build<TClient>(string slug, string title, string description, params Entry[] entries) =>
        new(slug, title, description, [.. entries.Select(e => new Operation(slug, typeof(TClient), e.Method, e.Slug, e.Title, e.Kind, e.Examples, e.PrefillWith))]);

    private static Entry Query(string method, string slug, string title) => new(method, slug, title, OperationKind.Query);

    private static Entry Create(string method, string slug, string title, string? examples = null) => new(method, slug, title, OperationKind.Create, examples);

    private static Entry Act(string method, string slug, string title, string? prefillWith = null) => new(method, slug, title, OperationKind.Action, PrefillWith: prefillWith);

    private static Entry Delete(string method) => new(method, "eliminar", "Eliminar", OperationKind.Delete);
}
