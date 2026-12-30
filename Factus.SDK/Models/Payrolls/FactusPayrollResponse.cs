using System.Text.Json;
using Factus.SDK.Models.Invoices;

namespace Factus.SDK.Models.Payrolls;

/// <summary>
/// Respuesta del API al crear u obtener una nómina electrónica.
/// </summary>
public sealed class FactusPayrollResponse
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
    /// Datos de la nómina electrónica.
    /// </summary>
    public FactusPayrollData Data { get; set; } = new();
}

/// <summary>
/// Datos de la nómina electrónica en la respuesta del API.
/// </summary>
/// <remarks>
/// El detalle de <see cref="Accruals"/> y <see cref="Deductions"/> se expone como
/// <see cref="JsonElement"/> sin tipar, porque Factus puede emitirlos como objeto (<c>{}</c>) o
/// como arreglo vacío (<c>[]</c>) según el caso.
/// </remarks>
public sealed class FactusPayrollData
{
    /// <summary>
    /// Código único de referencia de la nómina.
    /// </summary>
    public string? ReferenceCode { get; set; }

    /// <summary>
    /// Número asignado a la nómina electrónica.
    /// </summary>
    public string? Number { get; set; }

    /// <summary>
    /// Código Único de Nómina Electrónica (CUNE).
    /// </summary>
    public string? Cune { get; set; }

    /// <summary>
    /// URL o contenido del código QR de la nómina.
    /// </summary>
    public string? Qr { get; set; }

    /// <summary>
    /// Total de devengados de la nómina.
    /// </summary>
    public string? TotalAccruals { get; set; }

    /// <summary>
    /// Total de deducciones de la nómina.
    /// </summary>
    public string? TotalDeductions { get; set; }

    /// <summary>
    /// Saldo neto a pagar de la nómina.
    /// </summary>
    public string? NetBalance { get; set; }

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

    /// <summary>
    /// Errores de validación, cuando la operación falla.
    /// </summary>
    public Dictionary<string, string>? Errors { get; set; }

    /// <summary>
    /// Observación de la nómina.
    /// </summary>
    public string? Observation { get; set; }

    /// <summary>
    /// Período liquidado en la nómina.
    /// </summary>
    public FactusPayrollSettlementPeriod? SettlementPeriod { get; set; }

    /// <summary>
    /// Información del pago de la nómina.
    /// </summary>
    public FactusPayrollPayment? Payment { get; set; }

    /// <summary>
    /// Rango de numeración utilizado.
    /// </summary>
    public FactusPayrollNumberingRangeInfo? NumberingRange { get; set; }

    /// <summary>
    /// Empresa emisora de la nómina.
    /// </summary>
    public FactusPayrollCompany? Company { get; set; }

    /// <summary>
    /// Notas de ajuste relacionadas, sin tipar: la documentación oficial no define si llega como objeto o como arreglo.
    /// </summary>
    public JsonElement? RelatedDocuments { get; set; }

    /// <summary>
    /// Información del trabajador asociado a la nómina.
    /// </summary>
    public FactusPayrollWorker? Worker { get; set; }

    /// <summary>
    /// Detalle de devengados sin tipar. Puede llegar como objeto (<c>{}</c>) o como arreglo
    /// vacío (<c>[]</c>) según el caso.
    /// </summary>
    public JsonElement? Accruals { get; set; }

    /// <summary>
    /// Detalle de deducciones sin tipar. Puede llegar como objeto (<c>{}</c>) o como arreglo
    /// vacío (<c>[]</c>) según el caso.
    /// </summary>
    public JsonElement? Deductions { get; set; }
}

/// <summary>
/// Información del trabajador en la respuesta del API.
/// </summary>
public sealed class FactusPayrollWorker
{
    /// <summary>
    /// Tipo de documento de identificación.
    /// </summary>
    public FactusCodeName? IdentificationDocument { get; set; }

    /// <summary>
    /// Número de identificación.
    /// </summary>
    public string? IdentificationNumber { get; set; }

    /// <summary>
    /// Nombre completo.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Dirección.
    /// </summary>
    public string? Address { get; set; }

    /// <summary>
    /// País.
    /// </summary>
    public FactusCodeName? Country { get; set; }

    /// <summary>
    /// Municipio.
    /// </summary>
    public FactusCodeName? Municipality { get; set; }

    /// <summary>
    /// Indica si tiene salario integral.
    /// </summary>
    public bool? HasIntegralSalary { get; set; }

    /// <summary>
    /// Indica si el trabajo se considera de alto riesgo.
    /// </summary>
    public bool? HasHighRisk { get; set; }

    /// <summary>
    /// Tipo de trabajador.
    /// </summary>
    public FactusCodeName? WorkerType { get; set; }

    /// <summary>
    /// Subtipo de trabajador.
    /// </summary>
    public FactusCodeName? WorkerSubtype { get; set; }

    /// <summary>
    /// Tipo de contrato.
    /// </summary>
    public FactusCodeName? ContractType { get; set; }

    /// <summary>
    /// Código de empleado, si se especificó.
    /// </summary>
    public string? EmployeeCode { get; set; }

    /// <summary>
    /// Fecha de ingreso (<c>YYYY-MM-DD</c>).
    /// </summary>
    public string? EntryDate { get; set; }

    /// <summary>
    /// Fecha de retiro (<c>YYYY-MM-DD</c>), si aplica.
    /// </summary>
    public string? RetirementDate { get; set; }

    /// <summary>
    /// Días laborados durante el período de pago.
    /// </summary>
    public string? DaysWorked { get; set; }

    /// <summary>
    /// Tiempo que lleva laborando en la empresa.
    /// </summary>
    public string? WorkedTime { get; set; }

    /// <summary>
    /// Sueldo base.
    /// </summary>
    public string? Salary { get; set; }
}

/// <summary>
/// Período de liquidación en la respuesta del API.
/// </summary>
public sealed class FactusPayrollSettlementPeriod
{
    /// <summary>
    /// Fecha de inicio (<c>YYYY-MM-DD</c>).
    /// </summary>
    public string? SettlementStartDate { get; set; }

    /// <summary>
    /// Fecha de fin (<c>YYYY-MM-DD</c>).
    /// </summary>
    public string? SettlementEndDate { get; set; }

    /// <summary>
    /// Tipo de período.
    /// </summary>
    public FactusCodeName? PayrollPeriod { get; set; }
}

/// <summary>
/// Información de pago en la respuesta del API.
/// </summary>
public sealed class FactusPayrollPayment
{
    /// <summary>
    /// Método de pago.
    /// </summary>
    public FactusCodeName? PaymentMethod { get; set; }

    /// <summary>
    /// Nombre del banco.
    /// </summary>
    public string? BankName { get; set; }

    /// <summary>
    /// Tipo de cuenta.
    /// </summary>
    public FactusCodeName? AccountType { get; set; }

    /// <summary>
    /// Número de cuenta.
    /// </summary>
    public string? AccountNumber { get; set; }

    /// <summary>
    /// Fechas de pago dentro del mes reportado (<c>YYYY-MM-DD</c>).
    /// </summary>
    public List<string>? PaymentDates { get; set; }
}

/// <summary>
/// Rango de numeración en la respuesta del API.
/// </summary>
public sealed class FactusPayrollNumberingRangeInfo
{
    /// <summary>
    /// Prefijo del rango.
    /// </summary>
    public string? Prefix { get; set; }

    /// <summary>
    /// Consecutivo de la nómina.
    /// </summary>
    public string? Current { get; set; }
}

/// <summary>
/// Empresa emisora en las respuestas de nómina y sus notas de ajuste.
/// </summary>
public sealed class FactusPayrollCompany
{
    /// <summary>
    /// URL del logotipo.
    /// </summary>
    public string? UrlLogo { get; set; }

    /// <summary>
    /// NIT, sin dígito de verificación.
    /// </summary>
    public string? Nit { get; set; }

    /// <summary>
    /// Dígito de verificación.
    /// </summary>
    public string? Dv { get; set; }

    /// <summary>
    /// Código CIIU de la actividad principal.
    /// </summary>
    public string? EconomicActivity { get; set; }

    /// <summary>
    /// Razón social.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Dirección.
    /// </summary>
    public string? Address { get; set; }

    /// <summary>
    /// Teléfono.
    /// </summary>
    public string? PhoneNumber { get; set; }

    /// <summary>
    /// Correo electrónico.
    /// </summary>
    public string? Email { get; set; }

    /// <summary>
    /// Municipio.
    /// </summary>
    public FactusMunicipality? Municipality { get; set; }
}
