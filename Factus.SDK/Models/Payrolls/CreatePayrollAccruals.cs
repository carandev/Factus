using System.Text.Json.Serialization;

namespace Factus.SDK.Models.Payrolls;

/// <summary>
/// Contenedor de devengados de nómina electrónica para <see cref="CreatePayrollRequest"/>.
/// Cada propiedad corresponde a una categoría documentada por Factus
/// (developers.factus.com.co/nomina/descripcion-de-campos) y se tipa contra una de las
/// formas compartidas de <see cref="PayrollAccrualAmount"/>,
/// <see cref="PayrollAccrualDescribedAmount"/>, <see cref="PayrollAccrualPercentageAmount"/>,
/// <see cref="PayrollAccrualQuantifiedAmount"/> o <see cref="PayrollOvertime"/>. Todas las
/// propiedades son nulables; solo se serializan las categorías efectivamente usadas.
/// </summary>
public sealed class CreatePayrollAccruals
{
    /// <summary>
    /// Categoría "suel" (sueldo trabajado).
    /// </summary>
    [JsonPropertyName("suel")]
    public PayrollAccrualAmount? Salary { get; set; }

    /// <summary>
    /// Categoría "dota" (dotación).
    /// </summary>
    [JsonPropertyName("dota")]
    public PayrollAccrualAmount? ClothingAllowance { get; set; }

    /// <summary>
    /// Categoría "apoy" (apoyo de sostenimiento).
    /// </summary>
    [JsonPropertyName("apoy")]
    public PayrollAccrualAmount? SustenanceSupport { get; set; }

    /// <summary>
    /// Categoría "tele" (teletrabajo).
    /// </summary>
    [JsonPropertyName("tele")]
    public PayrollAccrualAmount? Telework { get; set; }

    /// <summary>
    /// Categoría "reti" (pago por retiro, establecido por mutuo acuerdo).
    /// </summary>
    [JsonPropertyName("reti")]
    public PayrollAccrualAmount? RetroactivePay { get; set; }

    /// <summary>
    /// Categoría "inde" (indemnización).
    /// </summary>
    [JsonPropertyName("inde")]
    public PayrollAccrualAmount? Severance { get; set; }

    /// <summary>
    /// Categoría "rein" (reintegro).
    /// </summary>
    [JsonPropertyName("rein")]
    public PayrollAccrualAmount? Reimbursement { get; set; }

    /// <summary>
    /// Categoría "boni" (bonificaciones).
    /// </summary>
    [JsonPropertyName("boni")]
    public List<PayrollAccrualAmount>? Bonuses { get; set; }

    /// <summary>
    /// Categoría "bono" (bono salarial/no salarial).
    /// </summary>
    [JsonPropertyName("bono")]
    public List<PayrollAccrualAmount>? SalaryBonus { get; set; }

    /// <summary>
    /// Categoría "tra" (auxilio de transporte).
    /// </summary>
    [JsonPropertyName("tra")]
    public List<PayrollAccrualAmount>? TransportationAllowance { get; set; }

    /// <summary>
    /// Categoría "comp" (compensaciones).
    /// </summary>
    [JsonPropertyName("comp")]
    public List<PayrollAccrualAmount>? Compensation { get; set; }

    /// <summary>
    /// Categoría "auxi" (auxilios).
    /// </summary>
    [JsonPropertyName("auxi")]
    public List<PayrollAccrualAmount>? Allowances { get; set; }

    /// <summary>
    /// Categoría "comi" (comisiones).
    /// </summary>
    [JsonPropertyName("comi")]
    public List<PayrollAccrualAmount>? Commissions { get; set; }

    /// <summary>
    /// Categoría "terc" (pagos a terceros / vinculación económica).
    /// </summary>
    [JsonPropertyName("terc")]
    public List<PayrollAccrualAmount>? ThirdPartyPayment { get; set; }

    /// <summary>
    /// Categoría "anti" (anticipos).
    /// </summary>
    [JsonPropertyName("anti")]
    public List<PayrollAccrualAmount>? Advance { get; set; }

    /// <summary>
    /// Categoría "otro" (otros conceptos).
    /// </summary>
    [JsonPropertyName("otro")]
    public List<PayrollAccrualDescribedAmount>? OtherConcepts { get; set; }

    /// <summary>
    /// Categoría "cesa" (cesantías e intereses de cesantías).
    /// </summary>
    [JsonPropertyName("cesa")]
    public List<PayrollAccrualPercentageAmount>? SeveranceFund { get; set; }

    /// <summary>
    /// Categoría "prim" (prima de servicios).
    /// </summary>
    [JsonPropertyName("prim")]
    public PayrollAccrualQuantifiedAmount? ServiceBonus { get; set; }

    /// <summary>
    /// Categoría "lice" (licencias, p. ej. maternidad/paternidad).
    /// </summary>
    [JsonPropertyName("lice")]
    public List<PayrollAccrualQuantifiedAmount>? Leave { get; set; }

    /// <summary>
    /// Categoría "vaca" (vacaciones comunes/compensadas).
    /// </summary>
    [JsonPropertyName("vaca")]
    public List<PayrollAccrualQuantifiedAmount>? Vacation { get; set; }

    /// <summary>
    /// Categoría "inca" (incapacidades).
    /// </summary>
    [JsonPropertyName("inca")]
    public List<PayrollAccrualQuantifiedAmount>? Incapacity { get; set; }

    /// <summary>
    /// Categoría "huel" (huelgas legales). Esta categoría nunca envía monto.
    /// </summary>
    [JsonPropertyName("huel")]
    public List<PayrollAccrualQuantifiedAmount>? LegalStrike { get; set; }

    /// <summary>
    /// Categoría "hora" (horas extra y recargos).
    /// </summary>
    [JsonPropertyName("hora")]
    public List<PayrollOvertime>? Overtime { get; set; }
}
