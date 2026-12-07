using ImmoManager.Domain.Entities;
using ImmoManager.Logic.Exceptions;
using ImmoManager.Logic.Services;
using ImmoManager.UI.Forms;
using Microsoft.Extensions.DependencyInjection;

namespace ImmoManager.UI.Controls;

/// <summary>
/// Ansicht zur Verwaltung von Immobilien, zugehörigen Wohnungen und deren Raumaufteilungen (SRP).
/// </summary>
public partial class ImmobilienWohnungenControl : UserControl
{
    private IServiceScopeFactory? _scopeFactory;
    private List<Immobilie> _immobilien = [];
    private List<Wohnung> _aktuelleWohnungen = [];

    public event Func<Task>? DataChanged;

    public ImmobilienWohnungenControl()
    {
        InitializeComponent();
        UpdateButtonStates();
    }

    public void Initialize(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    public async Task ReloadAsync(int? selectImmobilieId = null, int? selectWohnungId = null)
    {
        if (_scopeFactory is null) return;

        var previousImmoId = selectImmobilieId ?? GetSelectedImmobilie()?.Id;
        var previousWohnungId = selectWohnungId ?? GetSelectedWohnung()?.Id;

        using var scope = _scopeFactory.CreateScope();
        var immobilieService = scope.ServiceProvider.GetRequiredService<IImmobilieService>();
        _immobilien = (await immobilieService.GetAllWithWohnungenAsync()).ToList();

        var rows = _immobilien.Select(i => new ImmobilieRow(
            i.Id,
            string.IsNullOrWhiteSpace(i.Bezeichnung) ? "–" : i.Bezeichnung,
            i.Adresse,
            i)).ToList();

        gridImmobilien.SelectionChanged -= gridImmobilien_SelectionChanged;
        gridImmobilien.DataSource = rows;
        SelectRowById(gridImmobilien, previousImmoId, r => ((ImmobilieRow)r).Id);
        gridImmobilien.SelectionChanged += gridImmobilien_SelectionChanged;

        BindWohnungenForSelectedImmobilie(previousWohnungId);
        UpdateButtonStates();
    }

    private Immobilie? GetSelectedImmobilie() =>
        (gridImmobilien.CurrentRow?.DataBoundItem as ImmobilieRow)?.Entity;

    private Wohnung? GetSelectedWohnung() =>
        (gridWohnungen.CurrentRow?.DataBoundItem as WohnungRow)?.Entity;

    private void gridImmobilien_SelectionChanged(object? sender, EventArgs e)
    {
        BindWohnungenForSelectedImmobilie(null);
        UpdateButtonStates();
    }

    private void gridWohnungen_SelectionChanged(object? sender, EventArgs e)
    {
        BindDetailsForSelectedWohnung();
        UpdateButtonStates();
    }

    private async void gridImmobilien_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0) await ShowImmobilieDetailsAsync();
    }

    private async void gridWohnungen_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0) await EditWohnungAsync();
    }

    private async void btnImmoAdd_Click(object? sender, EventArgs e) => await CreateImmobilieAsync();

    private async void btnImmoDetails_Click(object? sender, EventArgs e) => await ShowImmobilieDetailsAsync();

    private void btnImmoDokumente_Click(object? sender, EventArgs e) => ShowImmobilieDokumente();

    private async void btnImmoEdit_Click(object? sender, EventArgs e) => await EditImmobilieAsync();

    private async void btnImmoDelete_Click(object? sender, EventArgs e) => await DeleteImmobilieAsync();

    private async void btnWohnungAdd_Click(object? sender, EventArgs e) => await CreateWohnungAsync();

    private async void btnWohnungEdit_Click(object? sender, EventArgs e) => await EditWohnungAsync();

    private async void btnWohnungDelete_Click(object? sender, EventArgs e) => await DeleteWohnungAsync();

    private async void btnMieterAssign_Click(object? sender, EventArgs e) => await AssignMieterAsync();

    private void BindWohnungenForSelectedImmobilie(int? selectWohnungId)
    {
        var immo = GetSelectedImmobilie();
        if (immo is null)
        {
            lblWohnungenTitel.Text = "Wohnungen (bitte links eine Immobilie auswählen)";
            _aktuelleWohnungen = [];
            gridWohnungen.DataSource = null;
            BindDetailsForSelectedWohnung();
            return;
        }

        lblWohnungenTitel.Text = $"Wohnungen – {immo.Anzeigename}";
        _aktuelleWohnungen = immo.Wohnungen;

        var rows = _aktuelleWohnungen.Select(w => new WohnungRow(
            w.Id,
            w.Bezeichnung,
            w.Wohnflaeche,
            w.AnzahlRaeume,
            w.MieterAnzeige,
            w.IstVermietet ? $"{w.SummeGesamtmiete:C2}" : "–",
            w)).ToList();

        gridWohnungen.SelectionChanged -= gridWohnungen_SelectionChanged;
        gridWohnungen.DataSource = rows;
        SelectRowById(gridWohnungen, selectWohnungId, r => ((WohnungRow)r).Id);
        gridWohnungen.SelectionChanged += gridWohnungen_SelectionChanged;

        BindDetailsForSelectedWohnung();
    }

    private void BindDetailsForSelectedWohnung()
    {
        var wohnung = GetSelectedWohnung();
        if (wohnung is null)
        {
            lblRaumDetailHeader.Text = "Raumaufteilung (Quadratmeter pro Raum)";
            lblMieterDetailHeader.Text = "Zugewiesene Mieter";
            gridRaeume.DataSource = null;
            gridWohnungMieter.DataSource = null;
            return;
        }

        lblRaumDetailHeader.Text = $"Raumaufteilung – {wohnung.Bezeichnung} (Summe: {wohnung.BerechneteRaumflaeche:N2} m²)";
        gridRaeume.DataSource = wohnung.Raeume.ToList();

        lblMieterDetailHeader.Text = wohnung.Mieter.Count == 0
            ? "Zugewiesene Mieter (keine – Wohnung frei)"
            : $"Zugewiesene Mieter ({wohnung.Mieter.Count}) – Summe: {wohnung.SummeGesamtmiete:C2}/Monat";
        gridWohnungMieter.DataSource = wohnung.Mieter.ToList();
    }

    private void UpdateButtonStates()
    {
        var hasImmo = GetSelectedImmobilie() is not null;
        var hasWohnung = GetSelectedWohnung() is not null;

        btnImmoDetails.Enabled = hasImmo;
        btnImmoDokumente.Enabled = hasImmo;
        btnImmoEdit.Enabled = hasImmo;
        btnImmoDelete.Enabled = hasImmo;
        btnWohnungAdd.Enabled = hasImmo;
        btnWohnungEdit.Enabled = hasWohnung;
        btnWohnungDelete.Enabled = hasWohnung;
        btnMieterAssign.Enabled = hasWohnung;
    }

    private async Task CreateImmobilieAsync()
    {
        if (_scopeFactory is null) return;

        using var dialog = new ImmobilieDialog();
        if (dialog.ShowDialog(FindForm()) != DialogResult.OK)
        {
            return;
        }

        await ExecuteSafeAsync(async () =>
        {
            using var scope = _scopeFactory.CreateScope();
            var service = scope.ServiceProvider.GetRequiredService<IImmobilieService>();
            var created = await service.CreateAsync(dialog.ResultImmobilie);
            await ReloadAsync(selectImmobilieId: created.Id);
            await NotifyDataChangedAsync();
        });
    }

    private async Task ShowImmobilieDetailsAsync()
    {
        var selected = GetSelectedImmobilie();
        if (selected is null) return;

        using var detailsDialog = new ImmobilieDetailsDialog(selected);
        detailsDialog.ShowDialog(FindForm());

        if (detailsDialog.DocumentsRequested)
        {
            ShowImmobilieDokumente();
        }
        else if (detailsDialog.EditRequested)
        {
            await EditImmobilieAsync();
        }
    }

    private void ShowImmobilieDokumente()
    {
        if (_scopeFactory is null) return;

        var selected = GetSelectedImmobilie();
        if (selected is null) return;

        using var docsDialog = new ImmobilieDokumenteDialog(_scopeFactory, selected);
        docsDialog.ShowDialog(FindForm());
    }

    private async Task EditImmobilieAsync()
    {
        if (_scopeFactory is null) return;

        var selected = GetSelectedImmobilie();
        if (selected is null) return;

        using var dialog = new ImmobilieDialog(selected);
        if (dialog.ShowDialog(FindForm()) != DialogResult.OK)
        {
            return;
        }

        await ExecuteSafeAsync(async () =>
        {
            using var scope = _scopeFactory.CreateScope();
            var service = scope.ServiceProvider.GetRequiredService<IImmobilieService>();
            await service.UpdateAsync(dialog.ResultImmobilie);
            await ReloadAsync(selectImmobilieId: selected.Id);
            await NotifyDataChangedAsync();
        });
    }

    private async Task DeleteImmobilieAsync()
    {
        if (_scopeFactory is null) return;

        var selected = GetSelectedImmobilie();
        if (selected is null) return;

        var confirm = MessageBox.Show(
            FindForm(),
            $"Soll die Immobilie '{selected.Anzeigename}' inklusive aller {selected.Wohnungen.Count} zugehörigen Wohnungen wirklich gelöscht werden?",
            "Immobilie löschen",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (confirm != DialogResult.Yes) return;

        await ExecuteSafeAsync(async () =>
        {
            using var scope = _scopeFactory.CreateScope();
            var service = scope.ServiceProvider.GetRequiredService<IImmobilieService>();
            await service.DeleteAsync(selected.Id);
            await ReloadAsync();
            await NotifyDataChangedAsync();
        });
    }

    private async Task CreateWohnungAsync()
    {
        if (_scopeFactory is null) return;

        var immo = GetSelectedImmobilie();
        if (immo is null) return;

        await ExecuteSafeAsync(async () =>
        {
            IReadOnlyList<Mieter> mieterListe;
            using (var scope = _scopeFactory.CreateScope())
            {
                mieterListe = await scope.ServiceProvider.GetRequiredService<IMieterService>().GetAllAsync();
            }

            using var dialog = new WohnungDialog(immo.Id, immo.Anzeigename, mieterListe);
            if (dialog.ShowDialog(FindForm()) != DialogResult.OK)
            {
                return;
            }

            using var saveScope = _scopeFactory.CreateScope();
            var service = saveScope.ServiceProvider.GetRequiredService<IWohnungService>();
            var created = await service.CreateAsync(dialog.ResultWohnung);
            await ReloadAsync(selectImmobilieId: immo.Id, selectWohnungId: created.Id);
            await NotifyDataChangedAsync();
        });
    }

    private async Task EditWohnungAsync()
    {
        if (_scopeFactory is null) return;

        var immo = GetSelectedImmobilie();
        var wohnung = GetSelectedWohnung();
        if (immo is null || wohnung is null) return;

        await ExecuteSafeAsync(async () =>
        {
            IReadOnlyList<Mieter> mieterListe;
            using (var scope = _scopeFactory.CreateScope())
            {
                mieterListe = await scope.ServiceProvider.GetRequiredService<IMieterService>().GetAllAsync();
            }

            using var dialog = new WohnungDialog(immo.Id, immo.Anzeigename, mieterListe, wohnung);
            if (dialog.ShowDialog(FindForm()) != DialogResult.OK)
            {
                return;
            }

            using var saveScope = _scopeFactory.CreateScope();
            var service = saveScope.ServiceProvider.GetRequiredService<IWohnungService>();
            await service.UpdateAsync(dialog.ResultWohnung);
            await ReloadAsync(selectImmobilieId: immo.Id, selectWohnungId: wohnung.Id);
            await NotifyDataChangedAsync();
        });
    }

    private async Task DeleteWohnungAsync()
    {
        if (_scopeFactory is null) return;

        var immo = GetSelectedImmobilie();
        var wohnung = GetSelectedWohnung();
        if (immo is null || wohnung is null) return;

        var confirm = MessageBox.Show(
            FindForm(),
            $"Soll die Wohnung '{wohnung.Bezeichnung}' wirklich gelöscht werden?",
            "Wohnung löschen",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (confirm != DialogResult.Yes) return;

        await ExecuteSafeAsync(async () =>
        {
            using var scope = _scopeFactory.CreateScope();
            var service = scope.ServiceProvider.GetRequiredService<IWohnungService>();
            await service.DeleteAsync(wohnung.Id);
            await ReloadAsync(selectImmobilieId: immo.Id);
            await NotifyDataChangedAsync();
        });
    }

    private async Task AssignMieterAsync()
    {
        if (_scopeFactory is null) return;

        var immo = GetSelectedImmobilie();
        var wohnung = GetSelectedWohnung();
        if (immo is null || wohnung is null) return;

        await ExecuteSafeAsync(async () =>
        {
            IReadOnlyList<Mieter> mieterListe;
            using (var scope = _scopeFactory.CreateScope())
            {
                mieterListe = await scope.ServiceProvider.GetRequiredService<IMieterService>().GetAllAsync();
            }

            using var dialog = new MieterZuweisenDialog(immo.Anzeigename, wohnung, mieterListe);
            if (dialog.ShowDialog(FindForm()) != DialogResult.OK)
            {
                return;
            }

            using var saveScope = _scopeFactory.CreateScope();
            var vermietungService = saveScope.ServiceProvider.GetRequiredService<IVermietungService>();
            await vermietungService.SetMieterForWohnungAsync(wohnung.Id, dialog.SelectedMieterIds);

            await ReloadAsync(selectImmobilieId: immo.Id, selectWohnungId: wohnung.Id);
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

    private static void SelectRowById(DataGridView grid, int? targetId, Func<object, int> idSelector)
    {
        if (grid.Rows.Count == 0)
        {
            return;
        }

        if (targetId.HasValue)
        {
            foreach (DataGridViewRow row in grid.Rows)
            {
                if (row.DataBoundItem is not null && idSelector(row.DataBoundItem) == targetId.Value)
                {
                    row.Selected = true;
                    grid.CurrentCell = row.Cells[0];
                    return;
                }
            }
        }

        grid.Rows[0].Selected = true;
        grid.CurrentCell = grid.Rows[0].Cells[0];
    }

    private sealed record ImmobilieRow(
        int Id,
        string Bezeichnung,
        string Adresse,
        Immobilie Entity);

    private sealed record WohnungRow(
        int Id,
        string Bezeichnung,
        decimal Wohnflaeche,
        int AnzahlRaeume,
        string MieterNamen,
        string GesamtmieteText,
        Wohnung Entity);
}
