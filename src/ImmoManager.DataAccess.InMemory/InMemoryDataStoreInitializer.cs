using ImmoManager.DataAccess.Abstractions;
using ImmoManager.Domain.Entities;

namespace ImmoManager.DataAccess.InMemory;

/// <summary>
/// Initialisiert den In-Memory-Speicher optional mit realistischen Beispieldaten.
/// </summary>
public sealed class InMemoryDataStoreInitializer : IDataStoreInitializer
{
    private readonly InMemoryDataStore _store;
    private readonly bool _seedDemoData;
    private bool _initialized;

    public string ProviderName => "InMemory (Demo)";

    public InMemoryDataStoreInitializer(InMemoryDataStore store, bool seedDemoData)
    {
        _store = store;
        _seedDemoData = seedDemoData;
    }

    public Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        lock (_store.SyncRoot)
        {
            if (_initialized || !_seedDemoData || _store.Immobilien.Count > 0)
            {
                _initialized = true;
                return Task.CompletedTask;
            }

            var immo1 = new Immobilie
            {
                Id = _store.NextImmobilieId(),
                Bezeichnung = "Stadthaus Lindenallee",
                Adresse = "Lindenallee 14, 80331 München",
                Flurnummer = "Flur 12 / 408-3"
            };

            var immo2 = new Immobilie
            {
                Id = _store.NextImmobilieId(),
                Bezeichnung = "Wohnanlage Parkblick",
                Adresse = "Parkstraße 27a, 80538 München",
                Flurnummer = "Flur 7 / 192-1"
            };

            _store.Immobilien.AddRange([immo1, immo2]);

            var mieter1 = new Mieter
            {
                Id = _store.NextMieterId(),
                Vorname = "Anna",
                Nachname = "Weber",
                Alter = 34,
                Telefonnummer = "+49 170 4829103",
                Grundmiete = 1180.00m,
                Nebenkosten = 240.00m,
                BezahlteKaution = 3540.00m,
                Einzugsdatum = new DateTime(2023, 4, 1),
                Auszugsdatum = null
            };

            var mieter2 = new Mieter
            {
                Id = _store.NextMieterId(),
                Vorname = "Markus",
                Nachname = "Hoffmann",
                Alter = 42,
                Telefonnummer = "+49 151 9034128",
                Grundmiete = 890.00m,
                Nebenkosten = 185.00m,
                BezahlteKaution = 2670.00m,
                Einzugsdatum = new DateTime(2022, 10, 15),
                Auszugsdatum = null
            };

            var mieter3 = new Mieter
            {
                Id = _store.NextMieterId(),
                Vorname = "Elena",
                Nachname = "Keller",
                Alter = 29,
                Telefonnummer = "+49 176 3182940",
                Grundmiete = 1450.00m,
                Nebenkosten = 290.00m,
                BezahlteKaution = 4350.00m,
                Einzugsdatum = new DateTime(2024, 1, 1),
                Auszugsdatum = new DateTime(2026, 12, 31)
            };

            _store.Mieter.AddRange([mieter1, mieter2, mieter3]);

            var wohnung1Id = _store.NextWohnungId();
            var wohnung1 = new Wohnung
            {
                Id = wohnung1Id,
                ImmobilieId = immo1.Id,
                Bezeichnung = "EG links",
                MieterIds = [mieter1.Id, mieter3.Id],
                Wohnflaeche = 76.50m,
                AnzahlRaeume = 3,
                Raeume =
                [
                    new Raum { Id = _store.NextRaumId(), WohnungId = wohnung1Id, Bezeichnung = "Wohnzimmer", Quadratmeter = 28.00m },
                    new Raum { Id = _store.NextRaumId(), WohnungId = wohnung1Id, Bezeichnung = "Schlafzimmer", Quadratmeter = 18.50m },
                    new Raum { Id = _store.NextRaumId(), WohnungId = wohnung1Id, Bezeichnung = "Küche & Essbereich", Quadratmeter = 16.00m },
                    new Raum { Id = _store.NextRaumId(), WohnungId = wohnung1Id, Bezeichnung = "Bad", Quadratmeter = 8.00m },
                    new Raum { Id = _store.NextRaumId(), WohnungId = wohnung1Id, Bezeichnung = "Flur", Quadratmeter = 6.00m }
                ]
            };

            var wohnung2Id = _store.NextWohnungId();
            var wohnung2 = new Wohnung
            {
                Id = wohnung2Id,
                ImmobilieId = immo1.Id,
                Bezeichnung = "1. OG rechts",
                MieterIds = [mieter2.Id],
                Wohnflaeche = 54.00m,
                AnzahlRaeume = 2,
                Raeume =
                [
                    new Raum { Id = _store.NextRaumId(), WohnungId = wohnung2Id, Bezeichnung = "Wohn-/Esszimmer", Quadratmeter = 26.00m },
                    new Raum { Id = _store.NextRaumId(), WohnungId = wohnung2Id, Bezeichnung = "Schlafzimmer", Quadratmeter = 15.00m },
                    new Raum { Id = _store.NextRaumId(), WohnungId = wohnung2Id, Bezeichnung = "Küche", Quadratmeter = 7.50m },
                    new Raum { Id = _store.NextRaumId(), WohnungId = wohnung2Id, Bezeichnung = "Bad", Quadratmeter = 5.50m }
                ]
            };

            var wohnung3Id = _store.NextWohnungId();
            var wohnung3 = new Wohnung
            {
                Id = wohnung3Id,
                ImmobilieId = immo2.Id,
                Bezeichnung = "DG Penthouse",
                MieterIds = [],
                Wohnflaeche = 98.00m,
                AnzahlRaeume = 4,
                Raeume =
                [
                    new Raum { Id = _store.NextRaumId(), WohnungId = wohnung3Id, Bezeichnung = "Wohnbereich", Quadratmeter = 38.00m },
                    new Raum { Id = _store.NextRaumId(), WohnungId = wohnung3Id, Bezeichnung = "Schlafzimmer", Quadratmeter = 20.00m },
                    new Raum { Id = _store.NextRaumId(), WohnungId = wohnung3Id, Bezeichnung = "Arbeitszimmer", Quadratmeter = 16.00m },
                    new Raum { Id = _store.NextRaumId(), WohnungId = wohnung3Id, Bezeichnung = "Küche", Quadratmeter = 14.00m },
                    new Raum { Id = _store.NextRaumId(), WohnungId = wohnung3Id, Bezeichnung = "Bad", Quadratmeter = 10.00m }
                ]
            };

            _store.Wohnungen.AddRange([wohnung1, wohnung2, wohnung3]);
            _initialized = true;
        }

        return Task.CompletedTask;
    }
}
