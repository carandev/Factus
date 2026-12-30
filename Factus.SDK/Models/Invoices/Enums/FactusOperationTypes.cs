namespace Factus.SDK.Models.Invoices.Enums;

/// <summary>
/// Códigos de tipo de operación vigentes en la API Factus, incluyendo los códigos
/// del sector salud (<c>SS-*</c>) que no pueden representarse en el enum <see cref="OperationType"/>.
/// </summary>
/// <remarks>
/// Este tipo es aditivo: <see cref="OperationType"/> permanece sin cambios para no romper
/// a los consumidores existentes. Use estas constantes cuando el tipo de operación requerido
/// sea uno de los códigos de sector salud.
/// </remarks>
public static class FactusOperationTypes
{
    /// <summary>
    /// Operación estándar. Código: <c>10</c>.
    /// </summary>
    public const string Standard = "10";

    /// <summary>
    /// Mandatos. Código: <c>11</c>.
    /// </summary>
    public const string Mandates = "11";

    /// <summary>
    /// Transporte de carga. Código: <c>12</c>.
    /// </summary>
    public const string Transport = "12";

    /// <summary>
    /// Factura del sector salud con CUFE. Código: <c>SS-CUFE</c>.
    /// </summary>
    public const string HealthCufe = "SS-CUFE";

    /// <summary>
    /// Factura de recaudo del sector salud. Código: <c>SS-Recaudo</c>.
    /// </summary>
    public const string HealthCollection = "SS-Recaudo";

    /// <summary>
    /// Reporte del sector salud. Código: <c>SS-Reporte</c>.
    /// </summary>
    public const string HealthReport = "SS-Reporte";

    /// <summary>
    /// Factura del sector salud sin aporte. Código: <c>SS-SinAporte</c>.
    /// </summary>
    public const string HealthWithoutContribution = "SS-SinAporte";
}
