namespace Factus.SDK.Models.PayrollAdjustmentNotes;

/// <summary>
/// Request para crear una nota de ajuste a nómina electrónica.
/// Endpoint: POST /v2/adjustment-payrolls
/// A diferencia de las notas de ajuste a documentos soporte, esta no corrige valores
/// (no lleva items/payment_details/provider) — es un mecanismo de cancelación que solo
/// referencia la nómina original.
/// </summary>
public sealed class CreatePayrollAdjustmentNoteRequest
{
    /// <summary>
    /// Número de la nómina electrónica original que se ajusta/cancela.
    /// </summary>
    public string? PayrollNumber { get; set; }

    /// <summary>
    /// Código único de referencia de la nota de ajuste. Debe ser único en el sistema.
    /// </summary>
    public string? ReferenceCode { get; set; }

    /// <summary>
    /// ID del rango de numeración. Igual que en nómina electrónica, es un identificador
    /// tipo ULID (string), no un entero.
    /// </summary>
    public string? NumberingRangeId { get; set; }
}
