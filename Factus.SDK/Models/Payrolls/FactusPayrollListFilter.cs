namespace Factus.SDK.Models.Payrolls;

/// <summary>
/// Filtros soportados al listar nóminas electrónicas.
/// </summary>
public sealed class FactusPayrollListFilter
{
    /// <summary>
    /// Filtra por el número de identificación del trabajador.
    /// </summary>
    public string? IdentificationNumber { get; set; }

    /// <summary>
    /// Filtra por el número de la nómina electrónica.
    /// </summary>
    public string? Number { get; set; }

    /// <summary>
    /// Filtra por el nombre del trabajador.
    /// </summary>
    public string? Names { get; set; }

    /// <summary>
    /// Construye el query string de filtros, listo para anexar a la URL de listado.
    /// </summary>
    public string ToQueryString()
    {
        var parameters = new List<string>();

        if (!string.IsNullOrEmpty(IdentificationNumber))
            parameters.Add($"filter[identification_number]={Uri.EscapeDataString(IdentificationNumber)}");

        if (!string.IsNullOrEmpty(Number))
            parameters.Add($"filter[number]={Uri.EscapeDataString(Number)}");

        if (!string.IsNullOrEmpty(Names))
            parameters.Add($"filter[names]={Uri.EscapeDataString(Names)}");

        return string.Join("&", parameters);
    }
}
