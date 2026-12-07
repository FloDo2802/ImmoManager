using ImmoManager.DataAccess.Abstractions;
using ImmoManager.DataAccess.Sqlite.DependencyInjection;
using ImmoManager.Domain.Entities;
using ImmoManager.Logic.DependencyInjection;
using ImmoManager.Logic.Services;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace ImmoManager.Tests;

/// <summary>
/// End-to-End-Integrationstests gegen eine echte lokale SQLite-Datenbankdatei inkl. m:n-Mieter-Verknüpfung.
/// </summary>
public sealed class SqliteRepositoryIntegrationTests : IDisposable
{
    private readonly string _dbFilePath;
    private readonly ServiceProvider _provider;

    public SqliteRepositoryIntegrationTests()
    {
        _dbFilePath = Path.Combine(Path.GetTempPath(), $"immomanager_test_{Guid.NewGuid():N}.db");

        var services = new ServiceCollection();
        services.AddSqliteDataAccess($"Data Source={_dbFilePath};Pooling=False");
        services.AddImmoManagerLogic();
        _provider = services.BuildServiceProvider();

        var initializer = _provider.GetRequiredService<IDataStoreInitializer>();
        initializer.InitializeAsync().GetAwaiter().GetResult();
    }

    [Fact]
    public async Task FullCrudAndMultiTenantLinking_PersistsCorrectlyInSqlite()
    {
        var immoService = _provider.GetRequiredService<IImmobilieService>();
        var wohnungService = _provider.GetRequiredService<IWohnungService>();
        var mieterService = _provider.GetRequiredService<IMieterService>();
        var vermietungService = _provider.GetRequiredService<IVermietungService>();

        var immo = await immoService.CreateAsync(new Immobilie
        {
            Bezeichnung = "Altbau Mitte",
            Adresse = "Schillerstraße 12, 70173 Stuttgart",
            Flurnummer = "Flur 4 / 215-7"
        });

        var wohnung = await wohnungService.CreateAsync(new Wohnung
        {
            ImmobilieId = immo.Id,
            Bezeichnung = "1. OG links",
            Wohnflaeche = 82.25m,
            AnzahlRaeume = 3,
            Raeume =
            [
                new Raum { Bezeichnung = "Wohnzimmer", Quadratmeter = 30.25m },
                new Raum { Bezeichnung = "Schlafzimmer", Quadratmeter = 20.00m },
                new Raum { Bezeichnung = "Küche", Quadratmeter = 18.00m },
                new Raum { Bezeichnung = "Bad", Quadratmeter = 14.00m }
            ]
        });

        var mieter1 = await mieterService.CreateAsync(new Mieter
        {
            Vorname = "Clara",
            Nachname = "Neumann",
            Alter = 37,
            Telefonnummer = "+49 172 8844221",
            Grundmiete = 700.50m,
            Nebenkosten = 149.50m,
            BezahlteKaution = 2100.00m,
            Einzugsdatum = new DateTime(2024, 5, 1),
            Auszugsdatum = null
        });

        var mieter2 = await mieterService.CreateAsync(new Mieter
        {
            Vorname = "Felix",
            Nachname = "Albrecht",
            Alter = 35,
            Telefonnummer = "+49 172 9911002",
            Grundmiete = 545.00m,
            Nebenkosten = 105.00m,
            BezahlteKaution = 1636.50m,
            Einzugsdatum = new DateTime(2024, 6, 15),
            Auszugsdatum = new DateTime(2026, 9, 30)
        });

        await vermietungService.SetMieterForWohnungAsync(wohnung.Id, [mieter1.Id, mieter2.Id]);

        var loaded = await wohnungService.GetByIdAsync(wohnung.Id);
        Assert.NotNull(loaded);
        Assert.Equal(82.25m, loaded.Wohnflaeche);
        Assert.Equal(4, loaded.Raeume.Count);
        Assert.Equal(82.25m, loaded.BerechneteRaumflaeche);
        Assert.Equal(2, loaded.Mieter.Count);
        Assert.Equal(1500.00m, loaded.SummeGesamtmiete);
        Assert.Equal(3736.50m, loaded.SummeKaution);

        var loadedClara = Assert.Single(loaded.Mieter, m => m.Id == mieter1.Id);
        Assert.Equal(new DateTime(2024, 5, 1), loadedClara.Einzugsdatum);
        Assert.Null(loadedClara.Auszugsdatum);

        var loadedFelix = Assert.Single(loaded.Mieter, m => m.Id == mieter2.Id);
        Assert.Equal(new DateTime(2024, 6, 15), loadedFelix.Einzugsdatum);
        Assert.Equal(new DateTime(2026, 9, 30), loadedFelix.Auszugsdatum);

        // Update Auszugsdatum von einem Datum zurück auf null
        loadedFelix.Auszugsdatum = null;
        await mieterService.UpdateAsync(loadedFelix);
        var reloadedFelix = await mieterService.GetByIdAsync(mieter2.Id);
        Assert.NotNull(reloadedFelix);
        Assert.Null(reloadedFelix.Auszugsdatum);

        // Update rooms and keep both tenants linked cleanly in a transaction
        loaded.Raeume =
        [
            new Raum { Bezeichnung = "Loft-Wohnbereich", Quadratmeter = 68.25m },
            new Raum { Bezeichnung = "Bad", Quadratmeter = 14.00m }
        ];
        loaded.AnzahlRaeume = 2;
        await wohnungService.UpdateAsync(loaded);

        var afterUpdate = await wohnungService.GetByIdAsync(wohnung.Id);
        Assert.NotNull(afterUpdate);
        Assert.Equal(2, afterUpdate.Raeume.Count);
        Assert.Equal(2, afterUpdate.Mieter.Count);
    }

    [Fact]
    public async Task ForeignKeys_EnforceCascadeOnMieterDeleteAndImmobilieDelete()
    {
        var immoService = _provider.GetRequiredService<IImmobilieService>();
        var wohnungService = _provider.GetRequiredService<IWohnungService>();
        var mieterService = _provider.GetRequiredService<IMieterService>();
        var vermietungService = _provider.GetRequiredService<IVermietungService>();

        var immo = await immoService.CreateAsync(new Immobilie
        {
            Adresse = "Testallee 99",
            Flurnummer = "Flur 1 / 1"
        });
        var wohnung = await wohnungService.CreateAsync(new Wohnung
        {
            ImmobilieId = immo.Id,
            Bezeichnung = "EG",
            Wohnflaeche = 55m,
            AnzahlRaeume = 2,
            Raeume = [new Raum { Bezeichnung = "Wohnzimmer", Quadratmeter = 35m }]
        });
        var mieter1 = await mieterService.CreateAsync(new Mieter
        {
            Vorname = "Lukas",
            Nachname = "Berg",
            Alter = 28,
            Telefonnummer = "0175 112233",
            Grundmiete = 450m,
            Nebenkosten = 90m,
            BezahlteKaution = 1350m
        });
        var mieter2 = await mieterService.CreateAsync(new Mieter
        {
            Vorname = "Hannah",
            Nachname = "Sommer",
            Alter = 27,
            Telefonnummer = "0175 445566",
            Grundmiete = 450m,
            Nebenkosten = 90m,
            BezahlteKaution = 1350m
        });

        await vermietungService.SetMieterForWohnungAsync(wohnung.Id, [mieter1.Id, mieter2.Id]);

        // 1. Einen Mieter löschen -> nur dessen Eintrag in wohnung_mieter entfällt, zweiter Mieter bleibt bestehen
        await mieterService.DeleteAsync(mieter1.Id);
        var wohnungAfterMieterDelete = await wohnungService.GetByIdAsync(wohnung.Id);
        Assert.NotNull(wohnungAfterMieterDelete);
        Assert.Single(wohnungAfterMieterDelete.Mieter);
        Assert.Equal(mieter2.Id, wohnungAfterMieterDelete.Mieter[0].Id);

        // 2. Immobilie löschen -> ON DELETE CASCADE auf wohnungen, wohnung_mieter & raeume
        await immoService.DeleteAsync(immo.Id);
        var wohnungAfterImmoDelete = await wohnungService.GetByIdAsync(wohnung.Id);
        Assert.Null(wohnungAfterImmoDelete);
    }

    [Fact]
    public async Task ImmobilieDokumente_CrudBlobRoundtripAndCascadeDelete_WorkInSqlite()
    {
        var immoService = _provider.GetRequiredService<IImmobilieService>();
        var dokumentService = _provider.GetRequiredService<IImmobilieDokumentService>();

        var immo = await immoService.CreateAsync(new Immobilie
        {
            Bezeichnung = "Haus West",
            Adresse = "Westring 4",
            Flurnummer = "Flur 8 / 19"
        });

        byte[] pdfBytes = [0x25, 0x50, 0x44, 0x46, 0x2D, 0x31, 0x2E, 0x37];
        byte[] docxBytes = [0x50, 0x4B, 0x03, 0x04];

        var rechnung = await dokumentService.CreateAsync(new ImmobilieDokument
        {
            ImmobilieId = immo.Id,
            Typ = DokumentTyp.Rechnung,
            Bezeichnung = "Dachreparatur",
            Dateiname = "Dachreparatur.pdf",
            Dateiinhalt = pdfBytes,
            BetragOhneMwst = 1000.00m,
            BetragInklMwst = 1190.00m
        });

        var grundsteuer = await dokumentService.CreateAsync(new ImmobilieDokument
        {
            ImmobilieId = immo.Id,
            Typ = DokumentTyp.Grundsteuer,
            Bezeichnung = "Grundsteuer 2026",
            Dateiname = "Grundsteuer_2026.docx",
            Dateiinhalt = docxBytes,
            BetragOhneMwst = null,
            BetragInklMwst = 380.25m
        });

        var list = await dokumentService.GetByImmobilieIdAsync(immo.Id);
        Assert.Equal(2, list.Count);
        Assert.All(list, d => Assert.Empty(d.Dateiinhalt));

        var fullRechnung = await dokumentService.GetByIdAsync(rechnung.Id);
        Assert.NotNull(fullRechnung);
        Assert.Equal(pdfBytes, fullRechnung.Dateiinhalt);
        Assert.Equal(1000.00m, fullRechnung.BetragOhneMwst);
        Assert.Equal(1190.00m, fullRechnung.BetragInklMwst);

        var fullGrundsteuer = await dokumentService.GetByIdAsync(grundsteuer.Id);
        Assert.NotNull(fullGrundsteuer);
        Assert.Null(fullGrundsteuer.BetragOhneMwst);
        Assert.Equal(380.25m, fullGrundsteuer.BetragInklMwst);

        // Metadaten aktualisieren ohne Datei neu hochzuladen -> BLOB muss erhalten bleiben
        fullRechnung.Bezeichnung = "Dachreparatur (korrigiert)";
        fullRechnung.Dateiinhalt = [];
        await dokumentService.UpdateAsync(fullRechnung);

        var reloadedRechnung = await dokumentService.GetByIdAsync(rechnung.Id);
        Assert.NotNull(reloadedRechnung);
        Assert.Equal("Dachreparatur (korrigiert)", reloadedRechnung.Bezeichnung);
        Assert.Equal(pdfBytes, reloadedRechnung.Dateiinhalt);

        // Immobilie löschen -> ON DELETE CASCADE entfernt zugehörige Dokumente
        await immoService.DeleteAsync(immo.Id);
        Assert.Null(await dokumentService.GetByIdAsync(rechnung.Id));
        Assert.Null(await dokumentService.GetByIdAsync(grundsteuer.Id));
    }

    public void Dispose()
    {
        _provider.Dispose();
        if (File.Exists(_dbFilePath))
        {
            File.Delete(_dbFilePath);
        }
    }
}
