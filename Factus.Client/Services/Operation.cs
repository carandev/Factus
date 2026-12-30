using System.Reflection;

namespace Factus.Client.Services;

public enum OperationKind
{
    Query,
    Create,
    Action,
    Delete
}

/// <summary>Un método del SDK que se puede ejecutar desde la interfaz.</summary>
public sealed class Operation
{
    public Operation(string moduleSlug, Type clientType, string methodName, string slug, string title, OperationKind kind, string? examples, string? prefillWith)
    {
        ModuleSlug = moduleSlug;
        ClientType = clientType;
        Method = clientType.GetMethod(methodName) ?? throw new ArgumentException($"{clientType.Name} no tiene el método {methodName}.", nameof(methodName));
        Slug = slug;
        Title = title;
        Kind = kind;
        Examples = examples;
        PrefillMethod = prefillWith is null ? null : clientType.GetMethod(prefillWith);
        Parameters = [.. Method.GetParameters().Where(p => p.ParameterType != typeof(CancellationToken))];
        ResponseType = Method.ReturnType.GetGenericArguments()[0];
    }

    public string ModuleSlug { get; }
    public Type ClientType { get; }
    public MethodInfo Method { get; }
    public string Slug { get; }
    public string Title { get; }
    public OperationKind Kind { get; }

    /// <summary>Grupo de ejemplos de <see cref="ReferenceData"/> que sirven para rellenar el formulario.</summary>
    public string? Examples { get; }

    /// <summary>Consulta sin parámetros cuyo resultado sirve de punto de partida del formulario.</summary>
    public MethodInfo? PrefillMethod { get; }

    public IReadOnlyList<ParameterInfo> Parameters { get; }
    public Type ResponseType { get; }

    public string Key => $"{ModuleSlug}/{Slug}";
    public string Href => $"/{Key}";
    public string SdkCall => $"{ClientType.Name}.{Method.Name}";

    /// <summary>Consultas que se pueden lanzar sin que el usuario complete nada.</summary>
    public bool RunsUnattended => Kind == OperationKind.Query && Parameters.All(p => p.HasDefaultValue);
}

public sealed record ApiModule(string Slug, string Title, string Description, IReadOnlyList<Operation> Operations);

public sealed record ModuleGroup(string Title, IReadOnlyList<ApiModule> Modules);
