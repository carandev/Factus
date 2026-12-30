namespace Factus.SDK.Models.Invoices;

/// <summary>
/// Establecimiento para CreateInvoiceRequest.
/// </summary>
public sealed class CreateInvoiceEstablishment
{
    /// <summary>
    /// Nombre del establecimiento.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Dirección.
    /// </summary>
    public string Address { get; set; } = string.Empty;

    /// <summary>
    /// Número de teléfono.
    /// </summary>
    public string PhoneNumber { get; set; } = string.Empty;

    /// <summary>
    /// Correo electrónico.
    /// </summary>
    public string? Email { get; set; }

    /// <summary>
    /// Código del municipio.
    /// </summary>
    public string? MunicipalityCode { get; set; }
}