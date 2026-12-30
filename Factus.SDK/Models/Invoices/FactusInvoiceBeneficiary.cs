namespace Factus.SDK.Models.Invoices;

/// <summary>
/// Datos del beneficiario (paciente) devueltos por Factus para una factura de salud.
/// </summary>
public sealed class FactusInvoiceBeneficiary
{
    /// <summary>
    /// Gets or sets the code and name of the beneficiary's identification document type.
    /// </summary>
    public FactusCodeName? IdentificationDocumentCode { get; set; }

    /// <summary>
    /// Gets or sets the beneficiary's identification number.
    /// </summary>
    public string? IdentificationNumber { get; set; }

    /// <summary>
    /// Gets or sets the beneficiary's first names.
    /// </summary>
    public string? Names { get; set; }

    /// <summary>
    /// Gets or sets the beneficiary's last names.
    /// </summary>
    public string? Surnames { get; set; }
}
