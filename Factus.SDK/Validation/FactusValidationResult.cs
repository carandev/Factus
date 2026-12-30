namespace Factus.SDK.Validation;

/// <summary>
/// Representa una violación de una regla de validación.
/// </summary>
/// <param name="Code">Código estable de la regla violada (p. ej. <c>health.required</c>).</param>
/// <param name="Path">Ruta en notación snake_case del campo afectado (p. ej. <c>items[0].mandate</c>).</param>
/// <param name="Message">Descripción legible de la violación.</param>
public sealed record FactusValidationError(string Code, string Path, string Message);

/// <summary>
/// Representa el resultado de validar una solicitud, incluyendo todas las violaciones encontradas.
/// </summary>
public sealed class FactusValidationResult
{
    /// <summary>
    /// Initializes a new instance of the <see cref="FactusValidationResult"/> class.
    /// </summary>
    /// <param name="errors">The violations found while validating the request.</param>
    public FactusValidationResult(IReadOnlyList<FactusValidationError> errors)
    {
        Errors = errors;
    }

    /// <summary>
    /// Gets the violations found while validating the request.
    /// </summary>
    /// <value>An empty collection when the request is valid.</value>
    public IReadOnlyList<FactusValidationError> Errors { get; }

    /// <summary>
    /// Gets a value that indicates whether the request has no violations.
    /// </summary>
    /// <value><see langword="true"/> if <see cref="Errors"/> is empty; otherwise, <see langword="false"/>.</value>
    public bool IsValid => Errors.Count == 0;
}
