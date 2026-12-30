using System.Reflection;
using Trazos.UI.Components;

namespace Factus.Client.Services;

public enum ArgumentKind
{
    Text,
    Page,
    Model,
    File,
    FileName
}

/// <summary>Valor que el usuario da a un parámetro del SDK.</summary>
public sealed class OperationArgument
{
    private static readonly Dictionary<string, string> Labels = new()
    {
        ["number"] = "Número del documento",
        ["referenceCode"] = "Código de referencia",
        ["rangeId"] = "ID del rango",
        ["billId"] = "ID de la factura recibida",
        ["eventType"] = "Evento",
        ["trackId"] = "CUFE, CUDE, CUDS o CUNE",
        ["identificationDocumentCode"] = "Tipo de documento de identidad",
        ["identificationNumber"] = "Número de identificación",
        ["refreshToken"] = "Refresh token",
    };

    private static readonly Dictionary<string, string> Helps = new()
    {
        ["number"] = "Número que Factus le dio al documento, con prefijo. Aparece en el listado.",
        ["referenceCode"] = "El código que asignaste al crear el documento.",
        ["rangeId"] = "Aparece en la columna ID del listado de rangos.",
        ["billId"] = "Aparece en la columna ID del listado de facturas recibidas.",
        ["eventType"] = "Evento RADIAN que se informa a la DIAN: acuse de recibo, aceptación, reclamo, etc.",
        ["trackId"] = "Código único con el que la DIAN identifica el documento.",
        ["identificationDocumentCode"] = "Clase de documento con el que se identifica la persona o empresa.",
        ["identificationNumber"] = "Si es un NIT, escríbelo sin guion ni dígito de verificación.",
        ["refreshToken"] = "Token que entrega la operación «Obtener token». Se rellena solo si ya la ejecutaste.",
    };

    public required string Name { get; init; }
    public required Type Type { get; init; }
    public required ArgumentKind Kind { get; init; }
    public IReadOnlyList<SelectOption<string>>? Options { get; private init; }

    public string? Text { get; set; } = string.Empty;
    public int Page { get; set; } = 1;
    public object? Model { get; set; }
    public byte[]? File { get; set; }

    public string Label => Labels.GetValueOrDefault(Name, Name);

    public string? Help => Helps.GetValueOrDefault(Name);

    public bool IsMissing => Kind switch
    {
        ArgumentKind.Text or ArgumentKind.FileName => string.IsNullOrWhiteSpace(Text),
        ArgumentKind.File => File is null,
        _ => false
    };

    public object? Value => Kind switch
    {
        ArgumentKind.Text => Text!.Trim(),
        ArgumentKind.FileName => Text,
        ArgumentKind.Page => Page,
        ArgumentKind.File => new MemoryStream(File!),
        _ => Model
    };

    public static OperationArgument Create(ParameterInfo parameter)
    {
        var kind = parameter switch
        {
            { ParameterType: var type } when type == typeof(Stream) => ArgumentKind.File,
            { ParameterType: var type } when type == typeof(int) => ArgumentKind.Page,
            { Name: "fileName" } => ArgumentKind.FileName,
            { ParameterType: var type } when type == typeof(string) => ArgumentKind.Text,
            _ => ArgumentKind.Model
        };

        var table = parameter.Name switch
        {
            "eventType" => FieldTables.Events,
            "identificationDocumentCode" => FieldTables.Find(string.Empty, "IdentificationDocumentCode", null),
            _ => null
        };

        return new OperationArgument
        {
            Name = parameter.Name!,
            Type = parameter.ParameterType,
            Kind = kind,
            Options = table is null ? null : CodeOptions.Build(ReferenceData.Tables[table], null, optional: false),
            Model = kind == ArgumentKind.Model ? ModelFactory.Create(parameter.ParameterType) : null
        };
    }
}
