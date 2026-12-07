using ImmoManager.Domain.Entities;

namespace ImmoManager.Logic.Validation;

/// <summary>
/// Validiert die Stammdaten eines Mieters (Name, Alter, Telefonnummer, Miete, Kaution, Ein- und Auszugsdatum).
/// </summary>
public sealed class MieterValidator : IValidator<Mieter>
{
    public ValidationResult Validate(Mieter entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(entity.Vorname))
        {
            errors.Add("Der Vorname des Mieters darf nicht leer sein.");
        }

        if (string.IsNullOrWhiteSpace(entity.Nachname))
        {
            errors.Add("Der Nachname des Mieters darf nicht leer sein.");
        }

        if (entity.Alter < 18 || entity.Alter > 120)
        {
            errors.Add("Das Alter des Mieters muss zwischen 18 und 120 Jahren liegen.");
        }

        if (string.IsNullOrWhiteSpace(entity.Telefonnummer))
        {
            errors.Add("Die Telefonnummer darf nicht leer sein.");
        }
        else if (entity.Telefonnummer.Trim().Length > 50)
        {
            errors.Add("Die Telefonnummer darf maximal 50 Zeichen lang sein.");
        }

        if (entity.Grundmiete < 0)
        {
            errors.Add("Die Grundmiete darf nicht negativ sein.");
        }

        if (entity.Nebenkosten < 0)
        {
            errors.Add("Die Nebenkosten dürfen nicht negativ sein.");
        }

        if (entity.BezahlteKaution < 0)
        {
            errors.Add("Die bezahlte Kaution darf nicht negativ sein.");
        }

        if (entity.Einzugsdatum == default || entity.Einzugsdatum.Year < 1900)
        {
            errors.Add("Bitte geben Sie ein gültiges Einzugsdatum an.");
        }

        if (entity.Auszugsdatum.HasValue && entity.Auszugsdatum.Value.Date < entity.Einzugsdatum.Date)
        {
            errors.Add("Das Auszugsdatum darf nicht vor dem Einzugsdatum liegen.");
        }

        return new ValidationResult(errors);
    }
}
