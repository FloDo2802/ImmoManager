namespace ImmoManager.Domain.Entities;

/// <summary>
/// Repräsentiert einen Mieter mit Stammdaten, Mietaufschlüsselung und gezahlter Kaution.
/// </summary>
public sealed class Mieter
{
    public int Id { get; set; }

    public string Vorname { get; set; } = string.Empty;

    public string Nachname { get; set; } = string.Empty;

    public int Alter { get; set; }

    public string Telefonnummer { get; set; } = string.Empty;

    /// <summary>
    /// Monatliche Kalt-/Grundmiete in Euro.
    /// </summary>
    public decimal Grundmiete { get; set; }

    /// <summary>
    /// Monatliche Nebenkostenvorauszahlung in Euro.
    /// </summary>
    public decimal Nebenkosten { get; set; }

    /// <summary>
    /// Monatliche Gesamtmiete (Grundmiete + Nebenkosten).
    /// </summary>
    public decimal Gesamtmiete => Grundmiete + Nebenkosten;

    /// <summary>
    /// Bereits bezahlte Mietkaution in Euro.
    /// </summary>
    public decimal BezahlteKaution { get; set; }

    public string VollstaendigerName => $"{Vorname} {Nachname}".Trim();
}
