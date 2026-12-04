using ImmoManager.DataAccess.Abstractions;
using ImmoManager.DataAccess.InMemory.DependencyInjection;
using ImmoManager.DataAccess.Sqlite.DependencyInjection;
using ImmoManager.Logic.DependencyInjection;
using ImmoManager.UI.Forms;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ImmoManager.UI.Composition;

/// <summary>
/// Composition Root der Anwendung (SRP): Verdrahtet das konfigurierte Backend mit Logic und UI.
/// Ein Wechsel des Backends (z. B. MySQL, PostgreSQL oder REST-Web-API) erfolgt ausschließlich hier.
/// </summary>
public static class ServiceProviderFactory
{
    public static DataAccessOptions LoadOptions()
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: false)
            .Build();

        var options = new DataAccessOptions();
        configuration.GetSection(DataAccessOptions.SectionName).Bind(options);
        return options;
    }

    public static ServiceProvider Build(DataAccessOptions options)
    {
        var services = new ServiceCollection();

        services.AddSingleton(options);

        switch (options.Provider.Trim().ToLowerInvariant())
        {
            case "sqlite":
                services.AddSqliteDataAccess(options.ConnectionString);
                break;

            case "inmemory":
                services.AddInMemoryDataAccess(options.SeedDemoData);
                break;

            default:
                throw new NotSupportedException(
                    $"Unbekannter DataAccess-Provider '{options.Provider}'. Unterstützt werden aktuell: 'Sqlite', 'InMemory'.");
        }

        services.AddImmoManagerLogic();
        services.AddTransient<MainForm>();

        return services.BuildServiceProvider();
    }
}
