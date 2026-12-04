using System.Globalization;
using ImmoManager.DataAccess.Abstractions;
using ImmoManager.UI.Composition;
using ImmoManager.UI.Forms;
using Microsoft.Extensions.DependencyInjection;

namespace ImmoManager.UI;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        var deCulture = CultureInfo.GetCultureInfo("de-DE");
        CultureInfo.DefaultThreadCurrentCulture = deCulture;
        CultureInfo.DefaultThreadCurrentUICulture = deCulture;

        ApplicationConfiguration.Initialize();

        var options = ServiceProviderFactory.LoadOptions();
        ServiceProvider? provider = null;

        try
        {
            provider = InitializeBackend(options);
        }
        catch (Exception ex) when (string.Equals(options.Provider, "Sqlite", StringComparison.OrdinalIgnoreCase))
        {
            var answer = MessageBox.Show(
                $"Die SQLite-Datenbank konnte nicht initialisiert werden:{Environment.NewLine}{Environment.NewLine}" +
                $"{ex.Message}{Environment.NewLine}{Environment.NewLine}" +
                "Möchten Sie ImmoManager stattdessen im InMemory-Demo-Modus starten?",
                "SQLite-Datenbank nicht verfügbar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (answer != DialogResult.Yes)
            {
                return;
            }

            var fallbackOptions = new DataAccessOptions
            {
                Provider = "InMemory",
                SeedDemoData = true
            };
            provider = InitializeBackend(fallbackOptions);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Fehler beim Initialisieren der Anwendung:{Environment.NewLine}{ex.Message}",
                "Startfehler",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return;
        }

        using (provider)
        {
            var mainForm = provider.GetRequiredService<MainForm>();
            Application.Run(mainForm);
        }
    }

    private static ServiceProvider InitializeBackend(DataAccessOptions options)
    {
        var provider = ServiceProviderFactory.Build(options);
        try
        {
            var initializer = provider.GetRequiredService<IDataStoreInitializer>();
            initializer.InitializeAsync().GetAwaiter().GetResult();
            return provider;
        }
        catch
        {
            provider.Dispose();
            throw;
        }
    }
}
