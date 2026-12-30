using System.Text.Json.Serialization;

namespace Factus.SDK.Models.Payrolls;

/// <summary>
/// Contenedor de deducciones de nómina electrónica para <see cref="CreatePayrollRequest"/>.
/// Cada propiedad corresponde a una categoría documentada por Factus
/// (developers.factus.com.co/nomina/descripcion-de-campos) y se tipa contra una de las
/// formas compartidas de <see cref="PayrollDeductionAmount"/>,
/// <see cref="PayrollDeductionDescribedAmount"/> o
/// <see cref="PayrollDeductionPercentageAmount"/>. Todas las propiedades son nulables;
/// solo se serializan las categorías efectivamente usadas.
/// </summary>
public sealed class CreatePayrollDeductions
{
    /// <summary>
    /// Categoría "pevo" (pensión voluntaria).
    /// </summary>
    [JsonPropertyName("pevo")]
    public PayrollDeductionAmount? VoluntaryPensionContribution { get; set; }

    /// <summary>
    /// Categoría "rete" (retención en la fuente).
    /// </summary>
    [JsonPropertyName("rete")]
    public PayrollDeductionAmount? WithholdingTax { get; set; }

    /// <summary>
    /// Categoría "afco" (cuenta AFC - ahorro para el fomento de la construcción).
    /// </summary>
    [JsonPropertyName("afco")]
    public PayrollDeductionAmount? ConstructionSavingsAccount { get; set; }

    /// <summary>
    /// Categoría "coop" (cooperativa).
    /// </summary>
    [JsonPropertyName("coop")]
    public PayrollDeductionAmount? Cooperative { get; set; }

    /// <summary>
    /// Categoría "emba" (embargo judicial/fiscal).
    /// </summary>
    [JsonPropertyName("emba")]
    public PayrollDeductionAmount? Garnishment { get; set; }

    /// <summary>
    /// Categoría "plan" (plan complementario de salud).
    /// </summary>
    [JsonPropertyName("plan")]
    public PayrollDeductionAmount? SupplementaryHealthPlan { get; set; }

    /// <summary>
    /// Categoría "educ" (educación).
    /// </summary>
    [JsonPropertyName("educ")]
    public PayrollDeductionAmount? Education { get; set; }

    /// <summary>
    /// Categoría "rein" (reintegro).
    /// </summary>
    [JsonPropertyName("rein")]
    public PayrollDeductionAmount? Reimbursement { get; set; }

    /// <summary>
    /// Categoría "deud" (deuda / préstamos).
    /// </summary>
    [JsonPropertyName("deud")]
    public PayrollDeductionAmount? Debt { get; set; }

    /// <summary>
    /// Categoría "sanc" (sanciones públicas/privadas).
    /// </summary>
    [JsonPropertyName("sanc")]
    public List<PayrollDeductionAmount>? Sanctions { get; set; }

    /// <summary>
    /// Categoría "terc" (pagos a terceros - deducciones).
    /// </summary>
    [JsonPropertyName("terc")]
    public List<PayrollDeductionAmount>? ThirdPartyDeduction { get; set; }

    /// <summary>
    /// Categoría "anti" (anticipos - deducciones).
    /// </summary>
    [JsonPropertyName("anti")]
    public List<PayrollDeductionAmount>? Advance { get; set; }

    /// <summary>
    /// Categoría "otra" (otras deducciones).
    /// </summary>
    [JsonPropertyName("otra")]
    public List<PayrollDeductionAmount>? OtherDeductions { get; set; }

    /// <summary>
    /// Categoría "libr" (libranza).
    /// </summary>
    [JsonPropertyName("libr")]
    public List<PayrollDeductionDescribedAmount>? PayrollLoan { get; set; }

    /// <summary>
    /// Categoría "salu" (salud).
    /// </summary>
    [JsonPropertyName("salu")]
    public PayrollDeductionPercentageAmount? Health { get; set; }

    /// <summary>
    /// Categoría "pens" (pensión).
    /// </summary>
    [JsonPropertyName("pens")]
    public PayrollDeductionPercentageAmount? Pension { get; set; }

    /// <summary>
    /// Categoría "dedu" (fondo de solidaridad pensional).
    /// </summary>
    [JsonPropertyName("dedu")]
    public PayrollDeductionPercentageAmount? PensionSolidarityFund { get; set; }

    /// <summary>
    /// Categoría "sind" (cuota sindical).
    /// </summary>
    [JsonPropertyName("sind")]
    public List<PayrollDeductionPercentageAmount>? UnionDues { get; set; }
}
