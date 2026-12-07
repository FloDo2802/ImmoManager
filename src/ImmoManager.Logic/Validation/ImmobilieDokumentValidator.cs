using ImmoManager.Domain.Entities;

namespace ImmoManager.Logic.Validation;

/// <summary>
/// Validiert Metadaten, Dateityp (PDF, Excel, Word) und Beträge eines Immobilien-Dokuments (SRP).
/// </summary>
public sealed class ImmobilieDokumentValidator : IValidator<ImmobilieDokument>
{
    public static readonly IReadOnlySet<string> ErlaubteDateiendungen =
        new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            ".pdf",
            ".xls",
            ".xlsx",
            ".doc",
            ".docx"
        };

    public ValidationResult Validate(ImmobilieDokument entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        var errors = new List<string>();

        if (entity.ImmobilieId <= 0)
        {
            errors.Add("Das Dokument muss einer gültigen Immobilie zugeordnet sein.");
        }

        if (!Enum.IsDefined(entity.Typ))
        {
            errors.Add("Bitte wählen Sie einen gültigen Dokumenttyp aus (Rechnung, Grundsteuer oder Sonstiges).");
        }

        if (string.IsNullOrWhiteSpace(entity.Bezeichnung))
        {
            errors.Add("Die Bezeichnung des Dokuments darf nicht leer sein.");
        }
        else if (entity.Bezeichnung.Trim().Length > 200)
        {
            errors.Add("Die Bezeichnung darf maximal 200 Zeichen lang sein.");
        }

        if (string.IsNullOrWhiteSpace(entity.Dateiname))
        {
            errors.Add("Bitte wählen Sie eine Datei (PDF, Excel oder Word) aus.");
        }
        else
        {
            var extension = Path.GetExtension(entity.Dateiname);
            if (string.IsNullOrWhiteSpace(extension) || !ErlaubteDateiendungen.Contains(extension))
            {
                errors.Add("Es werden ausschließlich PDF-, Excel- (.xls, .xlsx) und Word-Dateien (.doc, .docx) unterstützt.");
            }
        }

        if (entity.Id == 0 && entity.Dateiinhalt.Length == 0)
        {
            errors.Add("Die ausgewählte Datei ist leer oder konnte nicht gelesen werden.");
        }

        if (entity.BetragOhneMwst.HasValue && entity.BetragOhneMwst.Value < 0)
        {
            errors.Add("Der Betrag ohne MwSt. darf nicht negativ sein.");
        }

        if (entity.BetragInklMwst < 0)
        {
            errors.Add("Der Betrag inkl. MwSt. darf nicht negativ sein.");
        }

        if (entity.BetragOhneMwst.HasValue && entity.BetragInklMwst < entity.BetragOhneMwst.Value)
        {
            errors.Add("Der Betrag inkl. MwSt. darf nicht kleiner als der Betrag ohne MwSt. sein.");
        }

        return new ValidationResult(errors);
    }
}
