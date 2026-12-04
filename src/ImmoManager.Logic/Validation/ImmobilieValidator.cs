using ImmoManager.Domain.Entities;

namespace ImmoManager.Logic.Validation;

/// <summary>
/// Validiert die Stammdaten einer Immobilie (Adresse, Flurnummer).
/// </summary>
public sealed class ImmobilieValidator : IValidator<Immobilie>
{
    public ValidationResult Validate(Immobilie entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(entity.Adresse))
        {
            errors.Add("Die Adresse der Immobilie darf nicht leer sein.");
        }
        else if (entity.Adresse.Trim().Length > 255)
        {
            errors.Add("Die Adresse darf maximal 255 Zeichen lang sein.");
        }

        if (string.IsNullOrWhiteSpace(entity.Flurnummer))
        {
            errors.Add("Die Flurnummer darf nicht leer sein.");
        }
        else if (entity.Flurnummer.Trim().Length > 100)
        {
            errors.Add("Die Flurnummer darf maximal 100 Zeichen lang sein.");
        }

        if (entity.Bezeichnung.Trim().Length > 150)
        {
            errors.Add("Die Bezeichnung darf maximal 150 Zeichen lang sein.");
        }

        return new ValidationResult(errors);
    }
}
