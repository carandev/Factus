namespace Factus.SDK.Models.Payrolls;

/// <summary>
/// Forma compartida deducción "solo monto". Usada por las categorías con objeto único
/// (pevo, rete, afco, coop, emba, plan, educ, rein, deud) y con lista (sanc, terc, anti,
/// otra) de <see cref="CreatePayrollDeductions"/>.
/// </summary>
public sealed class PayrollDeductionAmount
{
    /// <summary>
    /// Código del tipo de deducción dentro de la categoría. Por defecto "1" salvo que la
    /// categoría puntual documente otro valor como obligatorio.
    /// </summary>
    public string? DeductionTypeCode { get; set; }

    /// <summary>
    /// Monto de la deducción.
    /// </summary>
    public string? Amount { get; set; }
}

/// <summary>
/// Forma compartida deducción "monto + descripción". Usada por la categoría "libr"
/// (libranza) de <see cref="CreatePayrollDeductions"/>.
/// </summary>
public sealed class PayrollDeductionDescribedAmount
{
    /// <summary>
    /// Código del tipo de deducción dentro de la categoría.
    /// </summary>
    public string? DeductionTypeCode { get; set; }

    /// <summary>
    /// Monto de la deducción.
    /// </summary>
    public string? Amount { get; set; }

    /// <summary>
    /// Descripción libre del concepto deducido.
    /// </summary>
    public string? Description { get; set; }
}

/// <summary>
/// Forma compartida deducción "porcentaje + monto". Usada por las categorías con objeto
/// único (salu, pens, dedu) y con lista (sind) de <see cref="CreatePayrollDeductions"/>.
/// </summary>
public sealed class PayrollDeductionPercentageAmount
{
    /// <summary>
    /// Código del tipo de deducción dentro de la categoría.
    /// </summary>
    public string? DeductionTypeCode { get; set; }

    /// <summary>
    /// Porcentaje aplicado (p. ej. tasa de salud, pensión o sindicato).
    /// </summary>
    public string? Percentage { get; set; }

    /// <summary>
    /// Monto de la deducción.
    /// </summary>
    public string? Amount { get; set; }
}
