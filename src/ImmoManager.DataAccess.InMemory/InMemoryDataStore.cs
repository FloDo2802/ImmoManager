using ImmoManager.Domain.Entities;

namespace ImmoManager.DataAccess.InMemory;

/// <summary>
/// Thread-sicherer In-Memory-Speicher als austauschbare Backend-Implementierung für Tests und Demo-Betrieb.
/// </summary>
public sealed class InMemoryDataStore
{
    public object SyncRoot { get; } = new();

    public List<Immobilie> Immobilien { get; } = [];

    public List<Wohnung> Wohnungen { get; } = [];

    public List<Mieter> Mieter { get; } = [];

    public List<ImmobilieDokument> Dokumente { get; } = [];

    private int _nextImmobilieId = 1;
    private int _nextWohnungId = 1;
    private int _nextRaumId = 1;
    private int _nextMieterId = 1;
    private int _nextDokumentId = 1;

    public int NextImmobilieId() => _nextImmobilieId++;
    public int NextWohnungId() => _nextWohnungId++;
    public int NextRaumId() => _nextRaumId++;
    public int NextMieterId() => _nextMieterId++;
    public int NextDokumentId() => _nextDokumentId++;

    public static Immobilie Clone(Immobilie source) => new()
    {
        Id = source.Id,
        Bezeichnung = source.Bezeichnung,
        Adresse = source.Adresse,
        Flurnummer = source.Flurnummer
    };

    public static Mieter Clone(Mieter source) => new()
    {
        Id = source.Id,
        Vorname = source.Vorname,
        Nachname = source.Nachname,
        Alter = source.Alter,
        Telefonnummer = source.Telefonnummer,
        Grundmiete = source.Grundmiete,
        Nebenkosten = source.Nebenkosten,
        BezahlteKaution = source.BezahlteKaution,
        Einzugsdatum = source.Einzugsdatum,
        Auszugsdatum = source.Auszugsdatum
    };

    public static Raum Clone(Raum source) => new()
    {
        Id = source.Id,
        WohnungId = source.WohnungId,
        Bezeichnung = source.Bezeichnung,
        Quadratmeter = source.Quadratmeter
    };

    public static ImmobilieDokument Clone(ImmobilieDokument source, bool includeContent = true) => new()
    {
        Id = source.Id,
        ImmobilieId = source.ImmobilieId,
        Typ = source.Typ,
        Bezeichnung = source.Bezeichnung,
        Dateiname = source.Dateiname,
        Dateiendung = source.Dateiendung,
        Dateiinhalt = includeContent ? source.Dateiinhalt.ToArray() : [],
        Dateigroesse = source.Dateiinhalt.LongLength,
        BetragOhneMwst = source.BetragOhneMwst,
        BetragInklMwst = source.BetragInklMwst,
        HinzugefuegtAm = source.HinzugefuegtAm
    };

    public Wohnung CloneWithMieter(Wohnung source)
    {
        var linkedMieter = source.MieterIds
            .Distinct()
            .Select(id => Mieter.FirstOrDefault(m => m.Id == id))
            .Where(m => m is not null)
            .OrderBy(m => m!.Nachname, StringComparer.OrdinalIgnoreCase)
            .ThenBy(m => m!.Vorname, StringComparer.OrdinalIgnoreCase)
            .ThenBy(m => m!.Id)
            .Select(m => Clone(m!))
            .ToList();

        return new Wohnung
        {
            Id = source.Id,
            ImmobilieId = source.ImmobilieId,
            Bezeichnung = source.Bezeichnung,
            MieterIds = linkedMieter.Select(m => m.Id).ToList(),
            Mieter = linkedMieter,
            Wohnflaeche = source.Wohnflaeche,
            AnzahlRaeume = source.AnzahlRaeume,
            Raeume = source.Raeume.Select(Clone).ToList()
        };
    }
}
