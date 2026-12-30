namespace Factus.SDK.Models.Invoices;

/// <summary>
/// Datos del mandante devueltos por Factus para un item de factura de mandatos.
/// </summary>
public sealed class FactusInvoiceMandate
{
    /// <summary>
    /// Tipo de documento de identidad del mandante.
    /// </summary>
    public FactusCodeName? IdentificationDocument { get; set; }

    /// <summary>
    /// Número del documento de identidad del mandante.
    /// </summary>
    public string? Document { get; set; }

    /// <summary>
    /// Dígito de verificación. <see langword="null"/> para personas naturales con cédula.
    /// </summary>
    public string? Dv { get; set; }
}
