using ImmoManager.Domain.Entities;
using ImmoManager.Logic.Exceptions;
using ImmoManager.Logic.Services;
using ImmoManager.UI.Forms;
using Microsoft.Extensions.DependencyInjection;

namespace ImmoManager.UI.Controls;

/// <summary>
/// Ansicht zur Verwaltung der Mieter-Stammdaten (Name, Alter, Telefon, Grundmiete, Nebenkosten, Kaution) (SRP).
/// </summary>
public partial class MieterControl : UserControl
{
    private IServiceScopeFactory? _scopeFactory;
    private List<MieterRow> _allRows = [];

    public event Func<Task>? DataChanged;

    public MieterControl()
    {
        InitializeComponent();
        UpdateButtonStates();
    }

    public void Initialize(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    public async Task ReloadAsync(int? selectMieterId = null)
    {
        if (_scopeFactory is null) return;

        var previousId = selectMieterId ?? GetSelectedMieter()?.Id;

        using var scope = _scopeFactory.CreateScope();
        var mieterService = scope.ServiceProvider.GetRequiredService<IMieterService>();
        var vermietungService = scope.ServiceProvider.GetRequiredService<IVermietungService>();

        var mieterListe = await mieterService.GetAllAsync();
        var uebersicht = await vermietungService.GetVermietungsUebersichtAsync();

        var wohnungenByMieter = uebersicht
            .SelectMany(u => u.Wohnung.MieterIds.Select(mieterId => (MieterId: mieterId, Item: u)))
            .GroupBy(x => x.MieterId)
            .ToDictionary(
                g => g.Key,
                g => string.Join(", ", g.Select(x => $"{x.Item.Immobilie.Anzeigename} – {x.Item.Wohnung.Bezeichnung}")));

        _allRows = mieterListe.Select(m => new MieterRow(
            m.Id,
            m.VollstaendigerName,
            m.Alter,
            m.Telefonnummer,
            m.Grundmiete,
            m.Nebenkosten,
            m.Gesamtmiete,
            m.BezahlteKaution,
            m.Einzugsdatum.ToString("dd.MM.yyyy"),
            m.Auszugsdatum.HasValue ? m.Auszugsdatum.Value.ToString("dd.MM.yyyy") : "–",
            wohnungenByMieter.GetValueOrDefault(m.Id, "(Keine Wohnung zugewiesen)"),
            m)).ToList();

        ApplyFilter(previousId);
    }

    private void txtSearch_TextChanged(object? sender, EventArgs e)
    {
        ApplyFilter(GetSelectedMieter()?.Id);
    }

    private void gridMieter_SelectionChanged(object? sender, EventArgs e)
    {
        UpdateButtonStates();
    }

    private async void gridMieter_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0) await EditMieterAsync();
    }

    private async void btnAdd_Click(object? sender, EventArgs e) => await CreateMieterAsync();

    private async void btnEdit_Click(object? sender, EventArgs e) => await EditMieterAsync();

    private async void btnDelete_Click(object? sender, EventArgs e) => await DeleteMieterAsync();

    private void ApplyFilter(int? selectId)
    {
        var query = txtSearch.Text.Trim();
        var filtered = string.IsNullOrWhiteSpace(query)
            ? _allRows
            : _allRows.Where(r =>
                r.Name.Contains(query, StringComparison.OrdinalIgnoreCase)
                || r.Telefonnummer.Contains(query, StringComparison.OrdinalIgnoreCase)
                || r.ZugewieseneWohnungen.Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();

        gridMieter.DataSource = filtered;

        if (selectId.HasValue)
        {
            foreach (DataGridViewRow row in gridMieter.Rows)
            {
                if (row.DataBoundItem is MieterRow mr && mr.Id == selectId.Value)
                {
                    row.Selected = true;
                    gridMieter.CurrentCell = row.Cells[0];
                    break;
                }
            }
        }

        UpdateButtonStates();
    }

    private Mieter? GetSelectedMieter() =>
        (gridMieter.CurrentRow?.DataBoundItem as MieterRow)?.Entity;

    private void UpdateButtonStates()
    {
        var hasSelection = GetSelectedMieter() is not null;
        btnEdit.Enabled = hasSelection;
        btnDelete.Enabled = hasSelection;
    }

    private async Task CreateMieterAsync()
    {
        if (_scopeFactory is null) return;

        using var dialog = new MieterDialog();
        if (dialog.ShowDialog(FindForm()) != DialogResult.OK)
        {
            return;
        }

        await ExecuteSafeAsync(async () =>
        {
            using var scope = _scopeFactory.CreateScope();
            var service = scope.ServiceProvider.GetRequiredService<IMieterService>();
            var created = await service.CreateAsync(dialog.ResultMieter);
            await ReloadAsync(selectMieterId: created.Id);
            await NotifyDataChangedAsync();
        });
    }

    private async Task EditMieterAsync()
    {
        if (_scopeFactory is null) return;

        var selected = GetSelectedMieter();
        if (selected is null) return;

        using var dialog = new MieterDialog(selected);
        if (dialog.ShowDialog(FindForm()) != DialogResult.OK)
        {
            return;
        }

        await ExecuteSafeAsync(async () =>
        {
            using var scope = _scopeFactory.CreateScope();
            var service = scope.ServiceProvider.GetRequiredService<IMieterService>();
            await service.UpdateAsync(dialog.ResultMieter);
            await ReloadAsync(selectMieterId: selected.Id);
            await NotifyDataChangedAsync();
        });
    }

    private async Task DeleteMieterAsync()
    {
        if (_scopeFactory is null) return;

        var selected = GetSelectedMieter();
        if (selected is null) return;

        var confirm = MessageBox.Show(
            FindForm(),
            $"Soll der Mieter '{selected.VollstaendigerName}' wirklich gelöscht werden? Eventuelle Wohnungszuordnungen werden dabei automatisch gelöst.",
            "Mieter löschen",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (confirm != DialogResult.Yes) return;

        await ExecuteSafeAsync(async () =>
        {
            using var scope = _scopeFactory.CreateScope();
            var service = scope.ServiceProvider.GetRequiredService<IMieterService>();
            await service.DeleteAsync(selected.Id);
            await ReloadAsync();
            await NotifyDataChangedAsync();
        });
    }

    private async Task ExecuteSafeAsync(Func<Task> action)
    {
        try
        {
            await action();
        }
        catch (ValidationException ex)
        {
            MessageBox.Show(FindForm(), ex.Message, "Validierungsfehler", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show(FindForm(), $"Ein Fehler ist aufgetreten:{Environment.NewLine}{ex.Message}", "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async Task NotifyDataChangedAsync()
    {
        if (DataChanged is not null)
        {
            await DataChanged.Invoke();
        }
    }

    private sealed record MieterRow(
        int Id,
        string Name,
        int Alter,
        string Telefonnummer,
        decimal Grundmiete,
        decimal Nebenkosten,
        decimal Gesamtmiete,
        decimal BezahlteKaution,
        string EinzugsdatumText,
        string AuszugsdatumText,
        string ZugewieseneWohnungen,
        Mieter Entity);
}
