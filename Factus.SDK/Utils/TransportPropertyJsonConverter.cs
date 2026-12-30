using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using Factus.SDK.Models.Invoices;

namespace Factus.SDK.Utils;

/// <summary>
/// Serializa <see cref="CreateInvoiceItemAdditionalProperty"/>. Para el código "03" (valor del
/// flete) Factus espera <c>value</c> y <c>quantity</c> como enteros JSON; para los demás códigos
/// son texto (ej. "REM0001").
/// </summary>
internal sealed class TransportPropertyJsonConverter : JsonConverter<CreateInvoiceItemAdditionalProperty>
{
    internal const string FreightCode = "03";

    /// <summary>Interpreta un entero escrito como "250000" o "250000.00", sin depender de la cultura.</summary>
    internal static bool TryParseInteger(string? text, out long value)
    {
        value = 0;

        if (!decimal.TryParse(text, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var number)
            || number != decimal.Truncate(number)
            || number > long.MaxValue)
            return false;

        value = (long)number;
        return true;
    }

    public override CreateInvoiceItemAdditionalProperty Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var element = JsonElement.ParseValue(ref reader);

        return new CreateInvoiceItemAdditionalProperty
        {
            Code = GetText(element, "code") ?? string.Empty,
            Name = GetText(element, "name"),
            Value = GetText(element, "value") ?? string.Empty,
            Quantity = GetText(element, "quantity"),
            UnitMeasureCode = GetText(element, "unit_measure_code")
        };
    }

    public override void Write(Utf8JsonWriter writer, CreateInvoiceItemAdditionalProperty value, JsonSerializerOptions options)
    {
        var isFreight = string.Equals(value.Code, FreightCode, StringComparison.Ordinal);

        writer.WriteStartObject();

        if (!string.IsNullOrEmpty(value.Code))
            writer.WriteString("code", value.Code);

        if (value.Name is not null)
            writer.WriteString("name", value.Name);

        WriteText(writer, "value", value.Value, isFreight);

        if (value.Quantity is not null)
            WriteText(writer, "quantity", value.Quantity, isFreight);

        if (value.UnitMeasureCode is not null)
            writer.WriteString("unit_measure_code", value.UnitMeasureCode);

        writer.WriteEndObject();
    }

    private static void WriteText(Utf8JsonWriter writer, string name, string text, bool asInteger)
    {
        // Un valor no entero se envía tal cual: el validador opt-in y la API lo reportan.
        if (asInteger && TryParseInteger(text, out var number))
            writer.WriteNumber(name, number);
        else
            writer.WriteString(name, text);
    }

    private static string? GetText(JsonElement element, string name)
        => element.TryGetProperty(name, out var property) && property.ValueKind != JsonValueKind.Null
            ? property.ToString()
            : null;
}
