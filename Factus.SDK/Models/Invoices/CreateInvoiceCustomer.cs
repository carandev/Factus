namespace Factus.SDK.Models.Invoices;

/// <summary>
/// Información del cliente para CreateInvoiceRequest.
/// Todos los campos requeridos dependen del tipo de cliente.
/// </summary>
public sealed class CreateInvoiceCustomer
{
    /// <summary>
    /// Código del tipo de documento de identificación.
    /// Default: "31" (NIT).
    /// Ver: <see cref="Enums.IdentificationDocumentType"/>
    /// </summary>
    public string IdentificationDocumentCode { get; set; } = "31";

    /// <summary>
    /// Número de identificación del cliente. Si es NIT, no incluir el DV.
    /// </summary>
    public string Identification { get; set; } = string.Empty;

    /// <summary>
    /// Dígito de verificación. Solo para clientes con NIT.
    /// Si no se envía, se calcula automáticamente.
    /// </summary>
    public string? Dv { get; set; }

    /// <summary>
    /// Código del tipo de organización legal.
    /// "1" = Persona jurídica (requiere Company).
    /// "2" = Persona natural (requiere Names).
    /// Ver: <see cref="Enums.LegalOrganizationType"/>
    /// </summary>
    public string LegalOrganizationCode { get; set; } = "1";

    /// <summary>
    /// Código del tributo. Default: "ZZ" (No aplica).
    /// Ver: <see cref="Enums.TributeCode"/>
    /// </summary>
    public string TributeCode { get; set; } = "ZZ";

    /// <summary>
    /// Razón social. Obligatorio si LegalOrganizationCode = "1".
    /// </summary>
    public string? Company { get; set; }

    /// <summary>
    /// Nombre comercial del cliente.
    /// </summary>
    public string? TradeName { get; set; }

    /// <summary>
    /// Nombres. Obligatorio si LegalOrganizationCode = "2".
    /// </summary>
    public string? Names { get; set; }

    /// <summary>
    /// Dirección del cliente.
    /// </summary>
    public string? Address { get; set; }

    /// <summary>
    /// Correo electrónico del cliente.
    /// </summary>
    public string? Email { get; set; }

    /// <summary>
    /// Número de teléfono del cliente.
    /// </summary>
    public string? Phone { get; set; }

    /// <summary>
    /// Código del municipio de Colombia. Solo para clientes colombianos.
    /// Use GET /v2/municipalities para obtener la lista de códigos válidos.
    /// </summary>
    public string? MunicipalityCode { get; set; }

    /// <summary>
    /// Código del país del cliente. Ver FactusReferenceTables.Countries.
    /// </summary>
    public string? CountryCode { get; set; }

    /// <summary>
    /// Códigos de responsabilidad fiscal. Si se omite, Factus usa "R-99-PN".
    /// </summary>
    public List<string>? Responsibilities { get; set; }
}