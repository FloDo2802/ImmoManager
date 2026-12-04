namespace ImmoManager.Logic.Validation;

/// <summary>
/// Generischer Vertrag für fachliche Entitäts-Validatoren (SRP).
/// </summary>
public interface IValidator<in T>
{
    ValidationResult Validate(T entity);
}
