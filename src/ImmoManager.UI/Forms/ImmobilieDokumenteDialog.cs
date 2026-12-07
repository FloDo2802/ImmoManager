using System.Diagnostics;
using ImmoManager.Domain.Entities;
using ImmoManager.Logic.Exceptions;
using ImmoManager.Logic.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ImmoManager.UI.Forms;

/// <summary>
/// Fenster zur Verwaltung aller Dokumente (PDF, Excel, Word) einer ausgewählten Immobilie (SRP).
/// </summary>
public partial class ImmobilieDokumenteDialog : Form
{
    private readonly IServiceScopeFactory? _scopeFactory;
    private readonly Immobilie? _immobilie;
    private List<ImmobilieDokument> _allDokumente = [];

    public ImmobilieDokumenteDialog()
    {
        InitializeComponent();
        if (cmbFilterTyp.Items.Count > 0)
        {
            cmbFilterTyp.SelectedIndex = 0;
        }

        UpdateButtonStates();
    }

    public ImmobilieDokumenteDialog(IServiceScopeFactory scopeFactory, Immobilie immobilie)
        : this()
    {
        _scopeFactory = scopeFactory;
        _immobilie = immobilie;

        Text = $"Dokumente – {immobilie.Anzeigename}";
        lblHeader.Text = $"Dokumente – {immobilie.Anzeigename}";
    }

    private async void ImmobilieDokumenteDialog_Shown(object? sender, EventArgs e)
    {
        await ReloadAsync();
    }

    private void cmbFilterTyp_SelectedIndexChanged(object? sender, EventArgs e)
    {
        ApplyFilter(GetSelectedDokument()?.Id);
    }

    private void gridDokumente_SelectionChanged(object? sender, EventArgs e)
    {
        UpdateButtonStates();
    }

    private async void gridDokumente_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0) await OpenSelectedDokumentAsync();
    }

    private async void btnAdd_Click(object? sender, EventArgs e) => await AddDokumentAsync();

    private async void btnEdit_Click(object? sender, EventArgs e) => await EditDokumentAsync();

    private async void btnOpen_Click(object? sender, EventArgs e) => await OpenSelectedDokumentAsync();

    private async void btnExport_Click(object? sender, EventArgs e) => await ExportSelectedDokumentAsync();

    private async void btnDelete_Click(object? sender, EventArgs e) => await DeleteDokumentAsync();

    private async Task ReloadAsync(int? selectId = null)
    {
        if (_scopeFactory is null || _immobilie is null) return;

        var previousId = selectId ?? GetSelectedDokument()?.Id;

        await ExecuteSafeAsync(async () =>
        {
            using var scope = _scopeFactory.CreateScope();
            var service = scope.ServiceProvider.GetRequiredService<IImmobilieDokumentService>();
            _allDokumente = (await service.GetByImmobilieIdAsync(_immobilie.Id)).ToList();
            ApplyFilter(previousId);
        });
    }

    private void ApplyFilter(int? selectId)
    {
        IEnumerable<ImmobilieDokument> filtered = cmbFilterTyp.SelectedIndex switch
        {
            1 => _allDokumente.Where(d => d.Typ == DokumentTyp.Rechnung),
            2 => _allDokumente.Where(d => d.Typ == DokumentTyp.Grundsteuer),
            3 => _allDokumente.Where(d => d.Typ == DokumentTyp.Sonstiges),
            _ => _allDokumente
        };

        var list = filtered.ToList();
        gridDokumente.DataSource = list;

        if (selectId.HasValue)
        {
            foreach (DataGridViewRow row in gridDokumente.Rows)
            {
                if (row.DataBoundItem is ImmobilieDokument doc && doc.Id == selectId.Value)
                {
                    row.Selected = true;
                    gridDokumente.CurrentCell = row.Cells[0];
                    break;
                }
            }
        }

        var summeInkl = list.Sum(d => d.BetragInklMwst);
        var dokumenteMitNetto = list.Where(d => d.BetragOhneMwst.HasValue).ToList();
        var nettoInfo = dokumenteMitNetto.Count > 0
            ? $" | Summe ohne MwSt. ({dokumenteMitNetto.Count} Dok.): {dokumenteMitNetto.Sum(d => d.BetragOhneMwst!.Value):C2}"
            : string.Empty;

        lblSumme.Text = $"{list.Count} Dokument(e) | Summe inkl. MwSt.: {summeInkl:C2}{nettoInfo}";
        UpdateButtonStates();
    }

    private ImmobilieDokument? GetSelectedDokument() =>
        gridDokumente.CurrentRow?.DataBoundItem as ImmobilieDokument;

    private void UpdateButtonStates()
    {
        var hasSelection = GetSelectedDokument() is not null;
        btnEdit.Enabled = hasSelection;
        btnOpen.Enabled = hasSelection;
        btnExport.Enabled = hasSelection;
        btnDelete.Enabled = hasSelection;
    }

    private async Task AddDokumentAsync()
    {
        if (_scopeFactory is null || _immobilie is null) return;

        using var dialog = new DokumentDialog(_immobilie.Id, _immobilie.Anzeigename);
        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        await ExecuteSafeAsync(async () =>
        {
            using var scope = _scopeFactory.CreateScope();
            var service = scope.ServiceProvider.GetRequiredService<IImmobilieDokumentService>();
            var created = await service.CreateAsync(dialog.ResultDokument);
            await ReloadAsync(selectId: created.Id);
        });
    }

    private async Task EditDokumentAsync()
    {
        if (_scopeFactory is null || _immobilie is null) return;

        var selected = GetSelectedDokument();
        if (selected is null) return;

        using var dialog = new DokumentDialog(_immobilie.Id, _immobilie.Anzeigename, selected);
        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        await ExecuteSafeAsync(async () =>
        {
            using var scope = _scopeFactory.CreateScope();
            var service = scope.ServiceProvider.GetRequiredService<IImmobilieDokumentService>();
            await service.UpdateAsync(dialog.ResultDokument);
            await ReloadAsync(selectId: selected.Id);
        });
    }

    private async Task OpenSelectedDokumentAsync()
    {
        if (_scopeFactory is null) return;

        var selected = GetSelectedDokument();
        if (selected is null) return;

        await ExecuteSafeAsync(async () =>
        {
            using var scope = _scopeFactory.CreateScope();
            var service = scope.ServiceProvider.GetRequiredService<IImmobilieDokumentService>();
            var fullDoc = await service.GetByIdAsync(selected.Id);
            if (fullDoc is null || fullDoc.Dateiinhalt.Length == 0)
            {
                MessageBox.Show(this, "Der Dateiinhalt konnte nicht geladen werden.", "Hinweis", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var tempDir = Path.Combine(Path.GetTempPath(), "ImmoManager", "Dokumente");
            Directory.CreateDirectory(tempDir);

            var safeFileName = string.Concat(fullDoc.Dateiname.Split(Path.GetInvalidFileNameChars()));
            var tempPath = Path.Combine(tempDir, $"{fullDoc.Id}_{safeFileName}");
            await File.WriteAllBytesAsync(tempPath, fullDoc.Dateiinhalt);

            Process.Start(new ProcessStartInfo(tempPath)
            {
                UseShellExecute = true
            });
        });
    }

    private async Task ExportSelectedDokumentAsync()
    {
        if (_scopeFactory is null) return;

        var selected = GetSelectedDokument();
        if (selected is null) return;

        await ExecuteSafeAsync(async () =>
        {
            using var scope = _scopeFactory.CreateScope();
            var service = scope.ServiceProvider.GetRequiredService<IImmobilieDokumentService>();
            var fullDoc = await service.GetByIdAsync(selected.Id);
            if (fullDoc is null || fullDoc.Dateiinhalt.Length == 0)
            {
                MessageBox.Show(this, "Der Dateiinhalt konnte nicht geladen werden.", "Hinweis", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            saveFileDialog.FileName = fullDoc.Dateiname;
            saveFileDialog.DefaultExt = fullDoc.Dateiendung.TrimStart('.');
            saveFileDialog.Filter = $"Originalformat (*{fullDoc.Dateiendung})|*{fullDoc.Dateiendung}|Alle Dateien (*.*)|*.*";

            if (saveFileDialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            await File.WriteAllBytesAsync(saveFileDialog.FileName, fullDoc.Dateiinhalt);
            MessageBox.Show(this, "Dokument wurde erfolgreich gespeichert.", "Export abgeschlossen", MessageBoxButtons.OK, MessageBoxIcon.Information);
        });
    }

    private async Task DeleteDokumentAsync()
    {
        if (_scopeFactory is null) return;

        var selected = GetSelectedDokument();
        if (selected is null) return;

        var confirm = MessageBox.Show(
            this,
            $"Soll das Dokument '{selected.Bezeichnung}' ({selected.Dateiname}) wirklich gelöscht werden?",
            "Dokument löschen",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (confirm != DialogResult.Yes) return;

        await ExecuteSafeAsync(async () =>
        {
            using var scope = _scopeFactory.CreateScope();
            var service = scope.ServiceProvider.GetRequiredService<IImmobilieDokumentService>();
            await service.DeleteAsync(selected.Id);
            await ReloadAsync();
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
            MessageBox.Show(this, ex.Message, "Validierungsfehler", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Ein Fehler ist aufgetreten:{Environment.NewLine}{ex.Message}", "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
