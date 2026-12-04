using ImmoManager.DataAccess.InMemory.DependencyInjection;
using ImmoManager.Domain.Entities;
using ImmoManager.Logic.DependencyInjection;
using ImmoManager.Logic.Services;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace ImmoManager.Tests;

public sealed class VermietungServiceTests
{
    private static ServiceProvider CreateTestProvider()
    {
        var services = new ServiceCollection();
        services.AddInMemoryDataAccess(seedDemoData: false);
        services.AddImmoManagerLogic();
        return services.BuildServiceProvider();
    }

    [Fact]
    public async Task AssignMultipleMieterAndClear_UpdatesWohnungAndKpis()
    {
        using var provider = CreateTestProvider();
        var immoService = provider.GetRequiredService<IImmobilieService>();
        var wohnungService = provider.GetRequiredService<IWohnungService>();
        var mieterService = provider.GetRequiredService<IMieterService>();
        var vermietungService = provider.GetRequiredService<IVermietungService>();

        var immo = await immoService.CreateAsync(new Immobilie
        {
            Bezeichnung = "Gartenhaus",
            Adresse = "Blumenstraße 8, 50667 Köln",
            Flurnummer = "Flur 9 / 41"
        });

        var wohnung = await wohnungService.CreateAsync(new Wohnung
        {
            ImmobilieId = immo.Id,
            Bezeichnung = "EG",
            Wohnflaeche = 62,
            AnzahlRaeume = 2
        });

        var mieter1 = await mieterService.CreateAsync(new Mieter
        {
            Vorname = "Julia",
            Nachname = "Bauer",
            Alter = 31,
            Telefonnummer = "0171 5552233",
            Grundmiete = 600.00m,
            Nebenkosten = 120.00m,
            BezahlteKaution = 1800.00m
        });

        var mieter2 = await mieterService.CreateAsync(new Mieter
        {
            Vorname = "Jonas",
            Nachname = "Weber",
            Alter = 33,
            Telefonnummer = "0171 4441122",
            Grundmiete = 500.00m,
            Nebenkosten = 110.00m,
            BezahlteKaution = 1500.00m
        });

        await vermietungService.SetMieterForWohnungAsync(wohnung.Id, [mieter1.Id, mieter2.Id]);

        var reloaded = await wohnungService.GetByIdAsync(wohnung.Id);
        Assert.NotNull(reloaded);
        Assert.Equal(2, reloaded.Mieter.Count);
        Assert.Equal(1330.00m, reloaded.SummeGesamtmiete);

        var kpisAfterAssign = await vermietungService.GetKennzahlenAsync();
        Assert.Equal(1, kpisAfterAssign.AnzahlImmobilien);
        Assert.Equal(1, kpisAfterAssign.AnzahlWohnungen);
        Assert.Equal(1, kpisAfterAssign.VermieteteWohnungen);
        Assert.Equal(1100.00m, kpisAfterAssign.SummeGrundmiete);
        Assert.Equal(230.00m, kpisAfterAssign.SummeNebenkosten);
        Assert.Equal(1330.00m, kpisAfterAssign.SummeGesamtmiete);
        Assert.Equal(3300.00m, kpisAfterAssign.SummeKautionen);

        await vermietungService.RemoveMieterFromWohnungAsync(wohnung.Id, mieter1.Id);
        var afterRemoveOne = await wohnungService.GetByIdAsync(wohnung.Id);
        Assert.NotNull(afterRemoveOne);
        Assert.Single(afterRemoveOne.Mieter);
        Assert.Equal(mieter2.Id, afterRemoveOne.Mieter[0].Id);

        await vermietungService.ClearMieterFromWohnungAsync(wohnung.Id);

        var kpisAfterClear = await vermietungService.GetKennzahlenAsync();
        Assert.Equal(0, kpisAfterClear.VermieteteWohnungen);
        Assert.Equal(1, kpisAfterClear.FreieWohnungen);
        Assert.Equal(0m, kpisAfterClear.SummeGesamtmiete);
    }

    [Fact]
    public async Task DeleteMieter_RemovesOnlyDeletedMieterFromWohnung()
    {
        using var provider = CreateTestProvider();
        var immoService = provider.GetRequiredService<IImmobilieService>();
        var wohnungService = provider.GetRequiredService<IWohnungService>();
        var mieterService = provider.GetRequiredService<IMieterService>();
        var vermietungService = provider.GetRequiredService<IVermietungService>();

        var immo = await immoService.CreateAsync(new Immobilie { Adresse = "Ring 1", Flurnummer = "F-1" });
        var wohnung = await wohnungService.CreateAsync(new Wohnung { ImmobilieId = immo.Id, Bezeichnung = "Whg 1", Wohnflaeche = 50, AnzahlRaeume = 2 });
        var mieter1 = await mieterService.CreateAsync(new Mieter
        {
            Vorname = "Tim",
            Nachname = "Schulz",
            Alter = 40,
            Telefonnummer = "0152 778899",
            Grundmiete = 700,
            Nebenkosten = 150,
            BezahlteKaution = 2100
        });
        var mieter2 = await mieterService.CreateAsync(new Mieter
        {
            Vorname = "Lisa",
            Nachname = "Krause",
            Alter = 38,
            Telefonnummer = "0152 112233",
            Grundmiete = 650,
            Nebenkosten = 140,
            BezahlteKaution = 1950
        });

        await vermietungService.SetMieterForWohnungAsync(wohnung.Id, [mieter1.Id, mieter2.Id]);
        await mieterService.DeleteAsync(mieter1.Id);

        var reloaded = await wohnungService.GetByIdAsync(wohnung.Id);
        Assert.NotNull(reloaded);
        Assert.Single(reloaded.Mieter);
        Assert.Equal(mieter2.Id, reloaded.Mieter[0].Id);
    }
}
