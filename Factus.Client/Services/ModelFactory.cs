using System.Reflection;

namespace Factus.Client.Services;

public static class ModelFactory
{
    /// <summary>Crea un modelo del SDK con sus objetos obligatorios ya inicializados.</summary>
    public static object Create(Type type)
    {
        var model = Activator.CreateInstance(type)!;

        foreach (var property in EditableProperties(type))
        {
            if (property.GetValue(model) is null && !property.PropertyType.IsValueType && property.PropertyType != typeof(string) && PropertyDocs.IsRequired(property))
                property.SetValue(model, Create(property.PropertyType));
        }

        return model;
    }

    // Las propiedades heredadas van después de las propias (ImportInvoiceRequest muestra primero el CUFE).
    public static PropertyInfo[] EditableProperties(Type type) =>
        [.. type.GetProperties().Where(p => p is { CanRead: true, CanWrite: true })];
}
