using Factus.SDK.Models.Invoices;

namespace Factus.SDK.Models.Payrolls;

/// <summary>
/// Respuesta del API al listar nóminas electrónicas.
/// </summary>
public sealed class FactusPayrollListResponse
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
    /// Datos paginados de la lista de nóminas electrónicas.
    /// </summary>
    public FactusPayrollListData Data { get; set; } = new();
}

/// <summary>
/// Contenedor paginado de nóminas electrónicas.
/// </summary>
public sealed class FactusPayrollListData
{
    /// <summary>
    /// Nóminas electrónicas de la página actual.
    /// </summary>
    public List<FactusPayrollListItem> Data { get; set; } = [];

    /// <summary>
    /// Información de paginación. Reutiliza la forma de
    /// <see cref="FactusInvoiceListPagination"/>, compartida por todos los módulos del SDK.
    /// </summary>
    public FactusInvoiceListPagination Pagination { get; set; } = new();
}

/// <summary>
/// Resumen de una nómina electrónica dentro de una respuesta de listado.
/// </summary>
public sealed class FactusPayrollListItem
{
    /// <summary>
    /// Código único de referencia de la nómina.
    /// </summary>
    public string ReferenceCode { get; set; } = string.Empty;

    /// <summary>
    /// Número asignado a la nómina electrónica.
    /// </summary>
    public string Number { get; set; } = string.Empty;

    /// <summary>
    /// Errores de validación, cuando aplica.
    /// </summary>
    public Dictionary<string, string>? Errors { get; set; }

    /// <summary>
    /// Indica si la nómina fue validada por la DIAN.
    /// </summary>
    public bool IsValidated { get; set; }

    /// <summary>
    /// Fecha y hora de validación ante la DIAN.
    /// </summary>
    public string? ValidatedAt { get; set; }

    /// <summary>
    /// Fecha y hora de creación de la nómina.
    /// </summary>
    public string? CreatedAt { get; set; }
}
