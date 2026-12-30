using Factus.SDK.Validation;

namespace Factus.SDK.Models.Payrolls;

/// <summary>
/// Request para crear nómina electrónica.
/// Endpoint: POST /v2/payrolls (sin sufijo "/validate", a diferencia de facturas y
/// documentos soporte).
/// </summary>
/// <remarks>
/// A diferencia de <see cref="Invoices.CreateInvoiceRequest"/>, todos los miembros son
/// nulables y ninguno recibe un valor por defecto (sin <c>= new()</c>). Esto permite que
/// el validador distinga entre "campo nunca asignado" y "campo presente con valor vacío",
/// en lugar de que un objeto anidado por defecto aparente estar presente.
/// </remarks>
public sealed class CreatePayrollRequest
{
    /// <summary>
    /// Código único de referencia de la nómina. Debe ser único en el sistema.
    /// </summary>
    public string? ReferenceCode { get; set; }

    /// <summary>
    /// Observación de la nómina.
    /// </summary>
    public string? Observation { get; set; }

    /// <summary>
    /// ID del rango de numeración de nómina electrónica. A diferencia del
    /// <c>NumberingRangeId</c> de facturas (entero), este es un identificador tipo ULID
    /// (string), consistente con <c>FactusPayrollNumberingRangeResponse.Id</c>.
    /// Solo se requiere si hay más de un rango activo.
    /// </summary>
    public string? NumberingRangeId { get; set; }

    /// <summary>
    /// Periodo de liquidación de la nómina.
    /// </summary>
    public CreatePayrollSettlementPeriod? SettlementPeriod { get; set; }

    /// <summary>
    /// Información de pago de la nómina.
    /// </summary>
    public CreatePayrollPayment? Payment { get; set; }

    /// <summary>
    /// Información del trabajador.
    /// </summary>
    public CreatePayrollWorker? Worker { get; set; }

    /// <summary>
    /// Devengados de la nómina. Requerido por el validador aunque el tipo sea nulable.
    /// </summary>
    public CreatePayrollAccruals? Accruals { get; set; }

    /// <summary>
    /// Deducciones de la nómina. Opcional.
    /// </summary>
    public CreatePayrollDeductions? Deductions { get; set; }

    /// <summary>
    /// Valida esta solicitud contra las reglas condicionalmente obligatorias confirmadas.
    /// Llamada opcional: <see cref="Factus.SDK.Clients.FactusPayrollClient.CreatePayrollAsync"/> no la
    /// invoca automáticamente y su comportamiento no cambia si el llamador no valida.
    /// </summary>
    /// <returns>Un <see cref="FactusValidationResult"/> con todas las violaciones encontradas.</returns>
    public FactusValidationResult Validate() => CreatePayrollRequestValidator.Validate(this);
}

/// <summary>
/// Periodo de liquidación para <see cref="CreatePayrollRequest"/>.
/// </summary>
public sealed class CreatePayrollSettlementPeriod
{
    /// <summary>
    /// Mes de liquidación.
    /// </summary>
    public string? Month { get; set; }

    /// <summary>
    /// Año de liquidación.
    /// </summary>
    public string? Year { get; set; }

    /// <summary>
    /// Código del tipo de periodo de nómina.
    /// </summary>
    public string? PayrollPeriodCode { get; set; }
}

/// <summary>
/// Información de pago para <see cref="CreatePayrollRequest"/>.
/// </summary>
public sealed class CreatePayrollPayment
{
    /// <summary>
    /// Código del método de pago. Cuando corresponde a un método de transferencia
    /// documentado, <see cref="BankName"/>, <see cref="AccountType"/> y
    /// <see cref="AccountNumber"/> son obligatorios.
    /// </summary>
    public string? PaymentMethodCode { get; set; }

    /// <summary>
    /// Nombre del banco. Obligatorio para métodos de pago por transferencia.
    /// </summary>
    public string? BankName { get; set; }

    /// <summary>
    /// Tipo de cuenta bancaria. Obligatorio para métodos de pago por transferencia.
    /// </summary>
    public string? AccountType { get; set; }

    /// <summary>
    /// Número de cuenta bancaria. Obligatorio para métodos de pago por transferencia.
    /// </summary>
    public string? AccountNumber { get; set; }

    /// <summary>
    /// Fechas (YYYY-MM-DD) de todos los pagos hechos al trabajador dentro del mes reportado.
    /// </summary>
    public List<string>? PaymentDates { get; set; }
}

/// <summary>
/// Información del trabajador para <see cref="CreatePayrollRequest"/>.
/// </summary>
public sealed class CreatePayrollWorker
{
    /// <summary>
    /// Código del tipo de documento de identificación del trabajador.
    /// </summary>
    public string? IdentificationDocumentCode { get; set; }

    /// <summary>
    /// Número de identificación del trabajador.
    /// </summary>
    public string? IdentificationNumber { get; set; }

    /// <summary>
    /// Primer nombre del trabajador.
    /// </summary>
    public string? FirstName { get; set; }

    /// <summary>
    /// Primer apellido del trabajador.
    /// </summary>
    public string? FirstSurname { get; set; }

    /// <summary>
    /// Segundo apellido del trabajador.
    /// </summary>
    public string? SecondSurname { get; set; }

    /// <summary>
    /// Dirección del trabajador.
    /// </summary>
    public string? Address { get; set; }

    /// <summary>
    /// Código de país del trabajador.
    /// </summary>
    public string? CountryCode { get; set; }

    /// <summary>
    /// Código del municipio de Colombia.
    /// </summary>
    public string? MunicipalityCode { get; set; }

    /// <summary>
    /// Indica si el trabajador tiene salario integral.
    /// </summary>
    public bool? HasIntegralSalary { get; set; }

    /// <summary>
    /// Indica si el trabajador tiene alto riesgo.
    /// </summary>
    public bool? HasHighRisk { get; set; }

    /// <summary>
    /// Subtipo de trabajador.
    /// </summary>
    public string? WorkerSubtype { get; set; }

    /// <summary>
    /// Tipo de contrato del trabajador.
    /// </summary>
    public string? ContractType { get; set; }

    /// <summary>
    /// Código interno del empleado.
    /// </summary>
    public string? EmployeeCode { get; set; }

    /// <summary>
    /// Código del tipo de trabajador.
    /// </summary>
    public string? WorkerTypeCode { get; set; }

    /// <summary>
    /// Salario del trabajador.
    /// </summary>
    public string? Salary { get; set; }

    /// <summary>
    /// Fecha de ingreso del trabajador.
    /// </summary>
    public string? EntryDate { get; set; }

    /// <summary>
    /// Días trabajados en el periodo liquidado.
    /// </summary>
    public int? DaysWorked { get; set; }

    /// <summary>
    /// Otros nombres del trabajador.
    /// </summary>
    public string? OtherNames { get; set; }

    /// <summary>
    /// Fecha de retiro (YYYY-MM-DD). Solo en el mes en que ocurre.
    /// </summary>
    public string? RetirementDate { get; set; }
}
