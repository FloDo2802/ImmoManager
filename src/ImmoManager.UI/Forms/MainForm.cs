using ImmoManager.DataAccess.Abstractions;
using ImmoManager.Logic.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ImmoManager.UI.Forms;

/// <summary>
/// Hauptfenster der ImmoManager-Anwendung (SRP: Navigation, Kennzahlen-Leiste und Koordination der Teilansichten).
/// </summary>
public partial class MainForm : Form
{
    private readonly IServiceScopeFactory? _scopeFactory;

    public MainForm()
    {
        InitializeComponent();
    }

    [ActivatorUtilitiesConstructor]
    public MainForm(IServiceScopeFactory scopeFactory, IDataStoreInitializer dataStoreInitializer)
        : this()
    {
        _scopeFactory = scopeFactory;
        lblBackendBadge.Text = $"Backend: {dataStoreInitializer.ProviderName}";
        lblBackendBadge.Left = pnlHeader.ClientSize.Width - lblBackendBadge.Width - 18;

        immobilienControl.Initialize(scopeFactory);
        mieterControl.Initialize(scopeFactory);
        vermietungControl.Initialize(scopeFactory);

        immobilienControl.DataChanged += RefreshAllAsync;
        mieterControl.DataChanged += RefreshAllAsync;
        vermietungControl.DataChanged += RefreshAllAsync;
    }

    private async void MainForm_Shown(object? sender, EventArgs e)
    {
        if (_scopeFactory is not null)
        {
            await RefreshAllAsync();
        }
    }

    private async Task RefreshAllAsync()
    {
        try
        {
            await immobilienControl.ReloadAsync();
            await mieterControl.ReloadAsync();
            await vermietungControl.ReloadAsync();
            await RefreshKpisAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                this,
                $"Fehler beim Aktualisieren der Daten:{Environment.NewLine}{ex.Message}",
                "Fehler",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private async Task RefreshKpisAsync()
    {
        if (_scopeFactory is null) return;

        using var scope = _scopeFactory.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<IVermietungService>();
        var kpis = await service.GetKennzahlenAsync();

        lblKpiImmobilienValue.Text = kpis.AnzahlImmobilien.ToString();
        lblKpiWohnungenValue.Text = $"{kpis.VermieteteWohnungen} / {kpis.AnzahlWohnungen}";
        lblKpiMieteValue.Text = $"{kpis.SummeGesamtmiete:C2}";
        lblKpiKautionValue.Text = $"{kpis.SummeKautionen:C2}";
    }
}
