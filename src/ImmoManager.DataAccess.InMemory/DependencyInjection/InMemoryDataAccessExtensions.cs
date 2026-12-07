using ImmoManager.DataAccess.Abstractions;
using ImmoManager.DataAccess.InMemory.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace ImmoManager.DataAccess.InMemory.DependencyInjection;

/// <summary>
/// Registriert das austauschbare In-Memory-Backend im DI-Container.
/// </summary>
public static class InMemoryDataAccessExtensions
{
    public static IServiceCollection AddInMemoryDataAccess(this IServiceCollection services, bool seedDemoData = true)
    {
        services.AddSingleton<InMemoryDataStore>();
        services.AddSingleton<IDataStoreInitializer>(sp =>
            new InMemoryDataStoreInitializer(sp.GetRequiredService<InMemoryDataStore>(), seedDemoData));
        services.AddScoped<IImmobilieRepository, InMemoryImmobilieRepository>();
        services.AddScoped<IWohnungRepository, InMemoryWohnungRepository>();
        services.AddScoped<IMieterRepository, InMemoryMieterRepository>();
        services.AddScoped<IImmobilieDokumentRepository, InMemoryImmobilieDokumentRepository>();
        return services;
    }
}
