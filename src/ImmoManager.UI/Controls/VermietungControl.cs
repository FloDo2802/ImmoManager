using ImmoManager.Domain.Entities;
using ImmoManager.Logic.Exceptions;
using ImmoManager.Logic.Models;
using ImmoManager.Logic.Services;
using ImmoManager.UI.Forms;
using Microsoft.Extensions.DependencyInjection;

namespace ImmoManager.UI.Controls;

/// <summary>
/// Gesamtübersicht aller Wohnungen über alle Immobilien hinweg zur schnellen Verknüpfung mit Mietern (SRP).
/// </summary>
public partial class VermietungControl : UserControl
{
    private IServiceScopeFactory? _scopeFactory;
    private List<VermietungsUebersichtItem> _allItems = [];

    public event Func<Task>? DataChanged;

    public VermietungControl()
    {
        InitializeComponent();
        if (cmbFilter.Items.Count > 0)
        {
            cmbFilter.SelectedIndex = 0;
        }

        UpdateButtonStates();
    }

    public void Initialize(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    public async Task ReloadAsync()
    {
        if (_scopeFactory is null) return;

        var previousWohnungId = GetSelectedItem()?.Wohnung.Id;

        using var scope = _scopeFactory.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<IVermietungService>();
        _allItems = (await service.GetVermietungsUebersichtAsync()).ToList();

        ApplyFilter(previousWohnungId);
    }

    private void cmbFilter_SelectedIndexChanged(object? sender, EventArgs e)
    {
        ApplyFilter(GetSelectedItem()?.Wohnung.Id);
    }

    private void gridVermietung_SelectionChanged(object? sender, EventArgs e)
    {
        UpdateButtonStates();
    }

    private async void gridVermietung_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0) await AssignMieterAsync();
    }

    private async void btnAssign_Click(object? sender, EventArgs e) => await AssignMieterAsync();

    private async void btnUnassign_Click(object? sender, EventArgs e) => await UnassignMieterAsync();

    private void ApplyFilter(int? selectWohnungId)
    {
        IEnumerable<VermietungsUebersichtItem> filtered = cmbFilter.SelectedIndex switch
        {
            1 => _allItems.Where(x => x.IstVermietet),
            2 => _allItems.Where(x => !x.IstVermietet),
            _ => _allItems
        };

        var rows = filtered.Select(item => new VermietungRow(
            item.Wohnung.Id,
            item.Immobilie.Anzeigename,
            item.Immobilie.Flurnummer,
            item.Wohnung.Bezeichnung,
            item.Wohnung.Wohnflaeche,
            item.IstVermietet ? $"Vermietet ({item.Mieter.Count})" : "Frei",
            item.IstVermietet ? string.Join(", ", item.Mieter.Select(m => $"{m.VollstaendigerName} ({m.Telefonnummer})")) : "–",
            item.IstVermietet ? $"{item.Wohnung.SummeGrundmiete:C2}" : "–",
            item.IstVermietet ? $"{item.Wohnung.SummeNebenkosten:C2}" : "–",
            item.IstVermietet ? $"{item.Wohnung.SummeGesamtmiete:C2}" : "–",
            item.IstVermietet ? $"{item.Wohnung.SummeKaution:C2}" : "–",
            item)).ToList();

        gridVermietung.DataSource = rows;

        if (selectWohnungId.HasValue)
        {
            foreach (DataGridViewRow row in gridVermietung.Rows)
            {
                if (row.DataBoundItem is VermietungRow vr && vr.WohnungId == selectWohnungId.Value)
                {
                    row.Selected = true;
                    gridVermietung.CurrentCell = row.Cells[0];
                    break;
                }
            }
        }

        UpdateButtonStates();
    }

    private VermietungsUebersichtItem? GetSelectedItem() =>
        (gridVermietung.CurrentRow?.DataBoundItem as VermietungRow)?.Item;

    private void UpdateButtonStates()
    {
        var item = GetSelectedItem();
        btnAssign.Enabled = item is not null;
        btnUnassign.Enabled = item is { IstVermietet: true };
    }

    private async Task AssignMieterAsync()
    {
        if (_scopeFactory is null) return;

        var item = GetSelectedItem();
        if (item is null) return;

        try
        {
            IReadOnlyList<Mieter> alleMieter;
            using (var scope = _scopeFactory.CreateScope())
            {
                alleMieter = await scope.ServiceProvider.GetRequiredService<IMieterService>().GetAllAsync();
            }

            using var dialog = new MieterZuweisenDialog(item.Immobilie.Anzeigename, item.Wohnung, alleMieter);
            if (dialog.ShowDialog(FindForm()) != DialogResult.OK)
            {
                return;
            }

            using var saveScope = _scopeFactory.CreateScope();
            var service = saveScope.ServiceProvider.GetRequiredService<IVermietungService>();
            await service.SetMieterForWohnungAsync(item.Wohnung.Id, dialog.SelectedMieterIds);

            await ReloadAsync();
            if (DataChanged is not null) await DataChanged.Invoke();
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

    private async Task UnassignMieterAsync()
    {
        if (_scopeFactory is null) return;

        var item = GetSelectedItem();
        if (item is null || !item.IstVermietet) return;

        var confirm = MessageBox.Show(
            FindForm(),
            $"Sollen alle Mieter-Verknüpfungen ({item.Wohnung.MieterAnzeige}) von der Wohnung '{item.Wohnung.Bezeichnung}' gelöst werden?",
            "Zuordnungen lösen",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirm != DialogResult.Yes) return;

        try
        {
            using var scope = _scopeFactory.CreateScope();
            var service = scope.ServiceProvider.GetRequiredService<IVermietungService>();
            await service.ClearMieterFromWohnungAsync(item.Wohnung.Id);
            await ReloadAsync();
            if (DataChanged is not null) await DataChanged.Invoke();
        }
        catch (Exception ex)
        {
            MessageBox.Show(FindForm(), $"Ein Fehler ist aufgetreten:{Environment.NewLine}{ex.Message}", "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private sealed record VermietungRow(
        int WohnungId,
        string Immobilie,
        string Flurnummer,
        string Wohnung,
        decimal Wohnflaeche,
        string Status,
        string MieterName,
        string GrundmieteText,
        string NebenkostenText,
        string GesamtmieteText,
        string KautionText,
        VermietungsUebersichtItem Item);
}
