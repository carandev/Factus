using Factus.SDK.Models.Payrolls;

namespace Factus.SDK.Models.PayrollAdjustmentNotes;

/// <summary>
/// Respuesta del API al crear u obtener una nota de ajuste a nómina electrónica.
/// </summary>
public sealed class FactusPayrollAdjustmentNoteResponse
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
    /// Datos de la nota de ajuste a nómina.
    /// </summary>
    public FactusPayrollAdjustmentNoteData Data { get; set; } = new();
}

/// <summary>
/// Datos de la nota de ajuste a nómina en la respuesta del API.
/// </summary>
public sealed class FactusPayrollAdjustmentNoteData
{
    /// <summary>
    /// Código único de referencia de la nota de ajuste.
    /// </summary>
    public string? ReferenceCode { get; set; }

    /// <summary>
    /// Número asignado a la nota de ajuste.
    /// </summary>
    public string? Number { get; set; }

    /// <summary>
    /// Número de la nómina electrónica original referenciada.
    /// </summary>
    public string? PayrollNumber { get; set; }

    /// <summary>
    /// Errores de validación, cuando la operación falla.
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

    /// <summary>
    /// Código único de la nota de ajuste ante la DIAN.
    /// </summary>
    public string? Cune { get; set; }

    /// <summary>
    /// URL del código QR para consultar el documento en la DIAN.
    /// </summary>
    public string? Qr { get; set; }

    /// <summary>
    /// Empresa emisora.
    /// </summary>
    public FactusPayrollCompany? Company { get; set; }

    /// <summary>
    /// Nómina a la que se aplicó la nota de ajuste.
    /// </summary>
    public FactusReferencedPayroll? Payroll { get; set; }
}

/// <summary>
/// Nómina referenciada por una nota de ajuste.
/// </summary>
public sealed class FactusReferencedPayroll
{
    /// <summary>
    /// Código de referencia de la nómina.
    /// </summary>
    public string? ReferenceCode { get; set; }

    /// <summary>
    /// Número de la nómina.
    /// </summary>
    public string? Number { get; set; }

    /// <summary>
    /// Código único de la nómina ante la DIAN.
    /// </summary>
    public string? Cune { get; set; }

    /// <summary>
    /// Trabajador. Factus solo devuelve nombre, identificación y municipio.
    /// </summary>
    public FactusPayrollWorker? Worker { get; set; }
}
