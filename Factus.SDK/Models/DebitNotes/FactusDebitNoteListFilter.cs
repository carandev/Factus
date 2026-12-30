namespace Factus.SDK.Models.DebitNotes;

public sealed class FactusDebitNoteListFilter
{
    /// <summary>
    /// Filtra por el número de identificación del cliente.
    /// </summary>
    public string? Identification { get; set; }

    /// <summary>
    /// Filtra por el nombre del cliente.
    /// </summary>
    public string? Names { get; set; }

    /// <summary>
    /// Filtra por el número de nota débito.
    /// </summary>
    public string? Number { get; set; }

    /// <summary>
    /// Filtra por el prefijo de la nota débito.
    /// </summary>
    public string? Prefix { get; set; }

    /// <summary>
    /// Filtra por código de referencia.
    /// </summary>
    public string? ReferenceCode { get; set; }

    /// <summary>
    /// Filtra por el estado de la nota débito (1 = validada, 0 = pendiente por validar).
    /// </summary>
    public int? Status { get; set; }

    public string ToQueryString()
    {
        var parameters = new List<string>();

        if (!string.IsNullOrEmpty(Identification))
            parameters.Add($"filter[identification]={Uri.EscapeDataString(Identification)}");

        if (!string.IsNullOrEmpty(Names))
            parameters.Add($"filter[names]={Uri.EscapeDataString(Names)}");

        if (!string.IsNullOrEmpty(Number))
            parameters.Add($"filter[number]={Uri.EscapeDataString(Number)}");

        if (!string.IsNullOrEmpty(Prefix))
            parameters.Add($"filter[prefix]={Uri.EscapeDataString(Prefix)}");

        if (!string.IsNullOrEmpty(ReferenceCode))
            parameters.Add($"filter[reference_code]={Uri.EscapeDataString(ReferenceCode)}");

        if (Status.HasValue)
            parameters.Add($"filter[status]={Status.Value}");

        return string.Join("&", parameters);
    }
}
