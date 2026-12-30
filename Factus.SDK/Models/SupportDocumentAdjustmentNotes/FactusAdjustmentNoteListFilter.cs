namespace Factus.SDK.Models.SupportDocumentAdjustmentNotes;

public sealed class FactusAdjustmentNoteListFilter
{
    /// <summary>
    /// Filtra por el número de identificación del proveedor.
    /// </summary>
    public string? Identification { get; set; }

    /// <summary>
    /// Filtra por el nombre del proveedor.
    /// </summary>
    public string? Names { get; set; }

    /// <summary>
    /// Filtra por el número de la nota de ajuste.
    /// </summary>
    public string? Number { get; set; }

    /// <summary>
    /// Filtra por el prefijo de la nota de ajuste.
    /// </summary>
    public string? Prefix { get; set; }

    /// <summary>
    /// Filtra por código de referencia.
    /// </summary>
    public string? ReferenceCode { get; set; }

    /// <summary>
    /// Filtra por el estado del documento (1 = validado, 0 = pendiente por validar).
    /// </summary>
    public int? Status { get; set; }

    /// <summary>
    /// Cantidad de registros por página. Default: 10.
    /// </summary>
    public int? PerPage { get; set; }

    /// <summary>
    /// Fecha de inicio del rango de creación (YYYY-MM-DD).
    /// </summary>
    public string? CreatedAtStartDate { get; set; }

    /// <summary>
    /// Fecha de fin del rango de creación (YYYY-MM-DD).
    /// </summary>
    public string? CreatedAtEndDate { get; set; }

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

        if (PerPage.HasValue)
            parameters.Add($"filter[per_page]={PerPage.Value}");

        if (!string.IsNullOrEmpty(CreatedAtStartDate))
            parameters.Add($"filter[created_at][start_date]={Uri.EscapeDataString(CreatedAtStartDate)}");

        if (!string.IsNullOrEmpty(CreatedAtEndDate))
            parameters.Add($"filter[created_at][end_date]={Uri.EscapeDataString(CreatedAtEndDate)}");

        return string.Join("&", parameters);
    }
}
