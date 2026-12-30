namespace Factus.SDK.Models.Payrolls;

/// <summary>
/// Forma compartida devengado "solo monto". Usada por las categorías con objeto único
/// (suel, dota, apoy, tele, reti, inde, rein) y con lista (boni, bono, tra, comp, auxi,
/// comi, terc, anti) de <see cref="CreatePayrollAccruals"/>.
/// </summary>
public sealed class PayrollAccrualAmount
{
    /// <summary>
    /// Código del tipo de devengado dentro de la categoría. Por defecto "1" salvo que la
    /// categoría puntual documente otro valor como obligatorio.
    /// </summary>
    public string? AccrualTypeCode { get; set; }

    /// <summary>
    /// Monto del devengado.
    /// </summary>
    public string? Amount { get; set; }
}

/// <summary>
/// Forma compartida devengado "monto + descripción". Usada por la categoría "otro"
/// (otros conceptos) de <see cref="CreatePayrollAccruals"/>.
/// </summary>
public sealed class PayrollAccrualDescribedAmount
{
    /// <summary>
    /// Código del tipo de devengado dentro de la categoría.
    /// </summary>
    public string? AccrualTypeCode { get; set; }

    /// <summary>
    /// Monto del devengado.
    /// </summary>
    public string? Amount { get; set; }

    /// <summary>
    /// Descripción libre del concepto devengado.
    /// </summary>
    public string? Description { get; set; }
}

/// <summary>
/// Forma compartida devengado "monto + porcentaje". Usada por la categoría "cesa"
/// (cesantías e intereses) de <see cref="CreatePayrollAccruals"/>.
/// </summary>
public sealed class PayrollAccrualPercentageAmount
{
    /// <summary>
    /// Código del tipo de devengado dentro de la categoría.
    /// </summary>
    public string? AccrualTypeCode { get; set; }

    /// <summary>
    /// Monto del devengado.
    /// </summary>
    public string? Amount { get; set; }

    /// <summary>
    /// Porcentaje aplicado (p. ej. tasa de interés de cesantías).
    /// </summary>
    public string? Percentage { get; set; }
}

/// <summary>
/// Forma compartida devengado "cantidad + monto + fechas". Usada por la categoría con
/// objeto único "prim" (prima de servicios) y con lista (lice, vaca, inca, huel) de
/// <see cref="CreatePayrollAccruals"/>. La categoría "huel" nunca envía monto.
/// </summary>
public sealed class PayrollAccrualQuantifiedAmount
{
    /// <summary>
    /// Código del tipo de devengado dentro de la categoría.
    /// </summary>
    public string? AccrualTypeCode { get; set; }

    /// <summary>
    /// Cantidad (p. ej. días) asociada al devengado. Documentada por Factus como entero.
    /// </summary>
    public int? Quantity { get; set; }

    /// <summary>
    /// Monto del devengado. Ausente para la categoría "huel" (huelgas legales).
    /// </summary>
    public string? Amount { get; set; }

    /// <summary>
    /// Fecha de inicio del periodo asociado.
    /// </summary>
    public string? StartDate { get; set; }

    /// <summary>
    /// Fecha de fin del periodo asociado.
    /// </summary>
    public string? EndDate { get; set; }
}

/// <summary>
/// Forma devengado para horas extra y recargos (categoría "hora") de
/// <see cref="CreatePayrollAccruals"/>.
/// </summary>
public sealed class PayrollOvertime
{
    /// <summary>
    /// Código del tipo de hora extra o recargo.
    /// </summary>
    public string? AccrualTypeCode { get; set; }

    /// <summary>
    /// Cantidad de horas. Documentada por Factus como entero.
    /// </summary>
    public int? Quantity { get; set; }

    /// <summary>
    /// Porcentaje de recargo aplicado.
    /// </summary>
    public string? Percentage { get; set; }

    /// <summary>
    /// Monto pagado por las horas extra o el recargo.
    /// </summary>
    public string? Amount { get; set; }

    /// <summary>
    /// Fecha y hora de inicio. Formato "yyyy-MM-dd HH:mm:ss".
    /// </summary>
    public string? StartDate { get; set; }

    /// <summary>
    /// Fecha y hora de fin. Formato "yyyy-MM-dd HH:mm:ss".
    /// </summary>
    public string? EndDate { get; set; }
}
