namespace Factus.SDK.Models.DocumentReception;

/// <summary>
/// Solicitud para emitir un evento RADIAN sobre una factura recibida
/// (acuse de recibo, reclamo, recibo del bien/servicio, aceptación expresa o tácita).
/// </summary>
public sealed class FactusReceptionEventRequest
{
    public string IdentificationDocumentCode { get; set; } = string.Empty;
    public string Identification { get; set; } = string.Empty;
    public string? Dv { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string JobTitle { get; set; } = string.Empty;
    public string OrganizationDepartment { get; set; } = string.Empty;

    /// <summary>
    /// Requerido únicamente para el evento 031 (Reclamo).
    /// </summary>
    public string? ClaimConceptCode { get; set; }
}
