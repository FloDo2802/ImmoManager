using ImmoManager.DataAccess.InMemory.DependencyInjection;
using ImmoManager.Domain.Entities;
using ImmoManager.Logic.DependencyInjection;
using ImmoManager.Logic.Exceptions;
using ImmoManager.Logic.Services;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace ImmoManager.Tests;

public sealed class ImmobilieWohnungServiceTests
{
    private static ServiceProvider CreateTestProvider()
    {
        var services = new ServiceCollection();
        services.AddInMemoryDataAccess(seedDemoData: false);
        services.AddImmoManagerLogic();
        return services.BuildServiceProvider();
    }

    [Fact]
    public async Task CreateImmobilieAndWohnungWithRooms_PersistsAndLoadsFullHierarchy()
    {
        using var provider = CreateTestProvider();
        var immoService = provider.GetRequiredService<IImmobilieService>();
        var wohnungService = provider.GetRequiredService<IWohnungService>();

        var immo = await immoService.CreateAsync(new Immobilie
        {
            Bezeichnung = "Eckhaus",
            Adresse = "Musterweg 5, 20095 Hamburg",
            Flurnummer = "Flur 3 / 88-2"
        });

        var wohnung = await wohnungService.CreateAsync(new Wohnung
        {
            ImmobilieId = immo.Id,
            Bezeichnung = "2. OG links",
            Wohnflaeche = 68.5m,
            AnzahlRaeume = 3,
            Raeume =
            [
                new Raum { Bezeichnung = "Wohnzimmer", Quadratmeter = 26.5m },
                new Raum { Bezeichnung = "Schlafzimmer", Quadratmeter = 18.0m },
                new Raum { Bezeichnung = "Küche", Quadratmeter = 14.0m },
                new Raum { Bezeichnung = "Bad", Quadratmeter = 10.0m }
            ]
        });

        var loadedImmobilien = await immoService.GetAllWithWohnungenAsync();
        Assert.Single(loadedImmobilien);
        Assert.Single(loadedImmobilien[0].Wohnungen);

        var loadedWohnung = loadedImmobilien[0].Wohnungen[0];
        Assert.Equal(wohnung.Id, loadedWohnung.Id);
        Assert.Equal(4, loadedWohnung.Raeume.Count);
        Assert.Equal(68.5m, loadedWohnung.BerechneteRaumflaeche);
    }

    [Fact]
    public async Task CreateWohnung_WithUnknownImmobilie_ThrowsValidationException()
    {
        using var provider = CreateTestProvider();
        var wohnungService = provider.GetRequiredService<IWohnungService>();

        await Assert.ThrowsAsync<ValidationException>(() => wohnungService.CreateAsync(new Wohnung
        {
            ImmobilieId = 999,
            Bezeichnung = "EG",
            Wohnflaeche = 45,
            AnzahlRaeume = 2
        }));
    }
}
