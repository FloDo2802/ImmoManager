using ImmoManager.Domain.Entities;

namespace ImmoManager.Logic.Validation;

/// <summary>
/// Validiert die Stammdaten einer Wohnung sowie aller hinterlegten Räume und Quadratmeterangaben.
/// </summary>
public sealed class WohnungValidator : IValidator<Wohnung>
{
    public ValidationResult Validate(Wohnung entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        var errors = new List<string>();

        if (entity.ImmobilieId <= 0)
        {
            errors.Add("Die Wohnung muss einer gültigen Immobilie zugeordnet sein.");
        }

        if (string.IsNullOrWhiteSpace(entity.Bezeichnung))
        {
            errors.Add("Die Wohnungsbezeichnung (z. B. 'EG links' oder 'Whg. 1') darf nicht leer sein.");
        }
        else if (entity.Bezeichnung.Trim().Length > 100)
        {
            errors.Add("Die Wohnungsbezeichnung darf maximal 100 Zeichen lang sein.");
        }

        if (entity.Wohnflaeche <= 0)
        {
            errors.Add("Die Wohnfläche muss größer als 0 m² sein.");
        }

        if (entity.AnzahlRaeume <= 0)
        {
            errors.Add("Die Anzahl der Räume muss mindestens 1 betragen.");
        }

        for (var i = 0; i < entity.Raeume.Count; i++)
        {
            var raum = entity.Raeume[i];
            if (string.IsNullOrWhiteSpace(raum.Bezeichnung))
            {
                errors.Add($"Raum #{i + 1}: Die Raumbezeichnung darf nicht leer sein.");
            }
            else if (raum.Bezeichnung.Trim().Length > 100)
            {
                errors.Add($"Raum '{raum.Bezeichnung}': Die Bezeichnung darf maximal 100 Zeichen lang sein.");
            }

            if (raum.Quadratmeter <= 0)
            {
                errors.Add($"Raum '{(string.IsNullOrWhiteSpace(raum.Bezeichnung) ? $"#{i + 1}" : raum.Bezeichnung)}': Die Quadratmeterangabe muss größer als 0 sein.");
            }
        }

        return new ValidationResult(errors);
    }
}
