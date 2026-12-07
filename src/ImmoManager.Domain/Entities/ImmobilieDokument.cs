namespace ImmoManager.Domain.Entities;

/// <summary>
/// Repräsentiert ein einer Immobilie zugeordnetes Dokument (PDF, Excel, Word) inkl. Typ, Bezeichnung und Beträgen.
/// </summary>
public sealed class ImmobilieDokument
{
    public int Id { get; set; }

    public int ImmobilieId { get; set; }

    /// <summary>
    /// Dokumenttyp (Rechnung, Grundsteuer, Sonstiges).
    /// </summary>
    public DokumentTyp Typ { get; set; } = DokumentTyp.Sonstiges;

    /// <summary>
    /// Fachliche Bezeichnung des Dokuments (z. B. "Grundsteuerbescheid 2026").
    /// </summary>
    public string Bezeichnung { get; set; } = string.Empty;

    /// <summary>
    /// Ursprünglicher Dateiname inkl. Dateiendung (z. B. "Rechnung_Heizung.pdf").
    /// </summary>
    public string Dateiname { get; set; } = string.Empty;

    /// <summary>
    /// Dateiendung in Kleinbuchstaben (z. B. ".pdf", ".xlsx", ".docx").
    /// </summary>
    public string Dateiendung { get; set; } = string.Empty;

    /// <summary>
    /// Binärer Dateiinhalt (bei Listenabfragen ggf. leer, wird über GetByIdAsync vollständig geladen).
    /// </summary>
    public byte[] Dateiinhalt { get; set; } = [];

    /// <summary>
    /// Dateigröße in Bytes.
    /// </summary>
    public long Dateigroesse { get; set; }

    /// <summary>
    /// Optionaler Netto-Betrag ohne MwSt. in Euro.
    /// </summary>
    public decimal? BetragOhneMwst { get; set; }

    /// <summary>
    /// Brutto-Betrag inkl. MwSt. in Euro.
    /// </summary>
    public decimal BetragInklMwst { get; set; }

    /// <summary>
    /// Zeitstempel des Hinzufügens.
    /// </summary>
    public DateTime HinzugefuegtAm { get; set; } = DateTime.Now;

    public string TypAnzeige => Typ switch
    {
        DokumentTyp.Rechnung => "Rechnung",
        DokumentTyp.Grundsteuer => "Grundsteuer",
        _ => "Sonstiges"
    };

    public string DateigroesseAnzeige
    {
        get
        {
            var bytes = Dateigroesse > 0 ? Dateigroesse : Dateiinhalt.Length;
            if (bytes < 1024) return $"{bytes} B";
            if (bytes < 1024 * 1024) return $"{bytes / 1024.0:N1} KB";
            return $"{bytes / (1024.0 * 1024.0):N2} MB";
        }
    }
}
