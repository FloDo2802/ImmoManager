namespace ImmoManager.Domain.Entities;

/// <summary>
/// Repräsentiert eine Immobilie mit Stammdaten (Adresse, Flurnummer) und zugehörigen Wohnungen.
/// </summary>
public sealed class Immobilie
{
    public int Id { get; set; }

    /// <summary>
    /// Optionale Kurzbezeichnung (z. B. "Mehrfamilienhaus Süd").
    /// </summary>
    public string Bezeichnung { get; set; } = string.Empty;

    /// <summary>
    /// Vollständige Anschrift der Immobilie.
    /// </summary>
    public string Adresse { get; set; } = string.Empty;

    /// <summary>
    /// Amtliche Flur- bzw. Flurstücksnummer.
    /// </summary>
    public string Flurnummer { get; set; } = string.Empty;

    /// <summary>
    /// Zugehörige Wohnungen innerhalb der Immobilie.
    /// </summary>
    public List<Wohnung> Wohnungen { get; set; } = [];

    /// <summary>
    /// Zugehörige Dokumente (PDF, Excel, Word) der Immobilie.
    /// </summary>
    public List<ImmobilieDokument> Dokumente { get; set; } = [];

    public string Anzeigename =>
        string.IsNullOrWhiteSpace(Bezeichnung)
            ? Adresse
            : $"{Bezeichnung} ({Adresse})";
}
