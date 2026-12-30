using System.Text.Json;
using System.Text.Json.Serialization;

namespace Factus.SDK.Models.Invoices;

/// <summary>
/// Link de paginación. Label puede ser string o número en JSON.
/// Page puede ser número o null.
/// Url puede ser string o null.
/// </summary>
public sealed class FactusPaginationLink
{
    /// <summary>
    /// URL como string, o null si no existe.
    /// </summary>
    public string? Url { get; set; }

    /// <summary>
    /// Label del link (ej: "1", "2", "« Anterior", "...").
    /// </summary>
    public string Label { get; set; } = string.Empty;

    public bool Active { get; set; }

    /// <summary>
    /// Número de página, o null si no aplica.
    /// </summary>
    public int? Page { get; set; }
}

/// <summary>
/// Custom converter para FactusPaginationLink que maneja label mixto (string/número).
/// </summary>
public sealed class FactusPaginationLinkConverter : JsonConverter<FactusPaginationLink>
{
    public override FactusPaginationLink Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var link = new FactusPaginationLink();

        if (reader.TokenType != JsonTokenType.StartObject)
            throw new JsonException();

        while (reader.Read())
        {
            if (reader.TokenType == JsonTokenType.EndObject)
                break;

            if (reader.TokenType == JsonTokenType.PropertyName)
            {
                var propertyName = reader.GetString();
                reader.Read();

                switch (propertyName?.ToLowerInvariant())
                {
                    case "url":
                        if (reader.TokenType == JsonTokenType.String)
                            link.Url = reader.GetString();
                        else if (reader.TokenType == JsonTokenType.Null)
                            link.Url = null;
                        else
                            link.Url = null;
                        break;

                    case "label":
                        if (reader.TokenType == JsonTokenType.String)
                            link.Label = reader.GetString() ?? string.Empty;
                        else if (reader.TokenType == JsonTokenType.Number)
                            link.Label = reader.GetInt32().ToString();
                        else
                            link.Label = string.Empty;
                        break;

                    case "active":
                        link.Active = reader.GetBoolean();
                        break;

                    case "page":
                        if (reader.TokenType == JsonTokenType.Number)
                            link.Page = reader.GetInt32();
                        else if (reader.TokenType == JsonTokenType.String && int.TryParse(reader.GetString(), out var pageNum))
                            link.Page = pageNum;
                        else
                            link.Page = null;
                        break;
                }
            }
        }

        return link;
    }

    public override void Write(Utf8JsonWriter writer, FactusPaginationLink value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();

        if (value.Url != null)
            writer.WriteString("url", value.Url);
        else
            writer.WriteNull("url");

        writer.WriteString("label", value.Label);
        writer.WriteBoolean("active", value.Active);

        if (value.Page.HasValue)
            writer.WriteNumber("page", value.Page.Value);
        else
            writer.WriteNull("page");

        writer.WriteEndObject();
    }
}