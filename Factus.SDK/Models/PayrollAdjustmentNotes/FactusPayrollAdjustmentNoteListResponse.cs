using Factus.SDK.Models.Invoices;

namespace Factus.SDK.Models.PayrollAdjustmentNotes;

/// <summary>
/// Respuesta del API al listar notas de ajuste a nómina electrónica.
/// </summary>
public sealed class FactusPayrollAdjustmentNoteListResponse
{
    /// <summary>
    /// Estado de la operación (OK, Error, etc).
    /// </summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>
    /// Mensaje descriptivo del resultado.
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Datos paginados de la lista de notas de ajuste.
    /// </summary>
    public FactusPayrollAdjustmentNoteListData Data { get; set; } = new();
}

/// <summary>
/// Contenedor paginado de notas de ajuste a nómina.
/// </summary>
public sealed class FactusPayrollAdjustmentNoteListData
{
    /// <summary>
    /// Notas de ajuste de la página actual.
    /// </summary>
    public List<FactusPayrollAdjustmentNoteListItem> Data { get; set; } = [];

    /// <summary>
    /// Información de paginación. Reutiliza la forma de
    /// <see cref="FactusInvoiceListPagination"/>, compartida por todos los módulos del SDK.
    /// </summary>
    public FactusInvoiceListPagination Pagination { get; set; } = new();
}

/// <summary>
/// Resumen de una nota de ajuste a nómina dentro de una respuesta de listado.
/// </summary>
public sealed class FactusPayrollAdjustmentNoteListItem
{
    /// <summary>
    /// Código único de referencia de la nota de ajuste.
    /// </summary>
    public string ReferenceCode { get; set; } = string.Empty;

    /// <summary>
    /// Número asignado a la nota de ajuste.
    /// </summary>
    public string Number { get; set; } = string.Empty;

    /// <summary>
    /// Errores de validación, cuando aplica.
    /// </summary>
    public Dictionary<string, string>? Errors { get; set; }

    /// <summary>
    /// Indica si la nota de ajuste fue validada por la DIAN.
    /// </summary>
    public bool IsValidated { get; set; }

    /// <summary>
    /// Fecha y hora de validación ante la DIAN.
    /// </summary>
    public string? ValidatedAt { get; set; }

    /// <summary>
    /// Fecha y hora de creación de la nota de ajuste.
    /// </summary>
    public string? CreatedAt { get; set; }
}
