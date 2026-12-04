using System.ComponentModel;
using ImmoManager.Domain.Entities;

namespace ImmoManager.UI.Forms;

/// <summary>
/// Modaler Dialog zum Anlegen und Bearbeiten einer Wohnung inkl. Raumaufteilung (Quadratmeter pro Raum) und Mehrfach-Mieterauswahl (SRP).
/// </summary>
public partial class WohnungDialog : Form
{
    private readonly int _id;
    private readonly int _immobilieId;
    private readonly BindingList<Raum> _raeume = [];

    public Wohnung ResultWohnung => new()
    {
        Id = _id,
        ImmobilieId = _immobilieId,
        Bezeichnung = txtBezeichnung.Text.Trim(),
        Wohnflaeche = numWohnflaeche.Value,
        AnzahlRaeume = (int)numAnzahlRaeume.Value,
        MieterIds = clbMieter.CheckedItems
            .OfType<MieterChoice>()
            .Select(c => c.Id)
            .ToList(),
        Raeume = _raeume.Select(r => new Raum
        {
            Id = r.Id,
            WohnungId = _id,
            Bezeichnung = r.Bezeichnung.Trim(),
            Quadratmeter = r.Quadratmeter
        }).ToList()
    };

    public WohnungDialog()
    {
        InitializeComponent();
        gridRaeume.DataSource = _raeume;
        UpdateRaumSummeLabel();
    }

    public WohnungDialog(int immobilieId, string immobilieAnzeigename, IReadOnlyList<Mieter> verfuegbareMieter, Wohnung? existing = null)
        : this()
    {
        _id = existing?.Id ?? 0;
        _immobilieId = immobilieId;

        Text = existing is null
            ? $"Neue Wohnung anlegen – {immobilieAnzeigename}"
            : $"Wohnung bearbeiten – {immobilieAnzeigename}";

        var assignedIds = existing?.MieterIds.ToHashSet() ?? [];

        clbMieter.Items.Clear();
        foreach (var mieter in verfuegbareMieter)
        {
            var choice = new MieterChoice(
                mieter.Id,
                $"{mieter.VollstaendigerName} ({mieter.Gesamtmiete:C2}/Monat, Tel. {mieter.Telefonnummer})");
            clbMieter.Items.Add(choice, assignedIds.Contains(mieter.Id));
        }

        if (existing is not null)
        {
            txtBezeichnung.Text = existing.Bezeichnung;
            numWohnflaeche.Value = Math.Clamp(existing.Wohnflaeche, numWohnflaeche.Minimum, numWohnflaeche.Maximum);
            numAnzahlRaeume.Value = Math.Clamp(existing.AnzahlRaeume, numAnzahlRaeume.Minimum, numAnzahlRaeume.Maximum);

            foreach (var raum in existing.Raeume)
            {
                _raeume.Add(new Raum
                {
                    Id = raum.Id,
                    WohnungId = raum.WohnungId,
                    Bezeichnung = raum.Bezeichnung,
                    Quadratmeter = raum.Quadratmeter
                });
            }
        }

        UpdateRaumSummeLabel();
    }

    private void btnAddRoom_Click(object? sender, EventArgs e)
    {
        var name = txtRaumBezeichnung.Text.Trim();
        if (string.IsNullOrWhiteSpace(name))
        {
            MessageBox.Show(this, "Bitte geben Sie eine Raumbezeichnung ein (z. B. 'Wohnzimmer').", "Hinweis", MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtRaumBezeichnung.Focus();
            return;
        }

        _raeume.Add(new Raum
        {
            Bezeichnung = name,
            Quadratmeter = numRaumQm.Value
        });

        txtRaumBezeichnung.Clear();
        txtRaumBezeichnung.Focus();
        UpdateRaumSummeLabel();
    }

    private void btnRemoveRoom_Click(object? sender, EventArgs e)
    {
        if (gridRaeume.CurrentRow?.DataBoundItem is Raum selected)
        {
            _raeume.Remove(selected);
            UpdateRaumSummeLabel();
        }
    }

    private void btnApplyFromRooms_Click(object? sender, EventArgs e)
    {
        if (_raeume.Count == 0)
        {
            MessageBox.Show(this, "Es wurden noch keine Räume eingetragen.", "Hinweis", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var sum = _raeume.Sum(r => r.Quadratmeter);
        numWohnflaeche.Value = Math.Clamp(sum, numWohnflaeche.Minimum, numWohnflaeche.Maximum);
        numAnzahlRaeume.Value = Math.Clamp(_raeume.Count, numAnzahlRaeume.Minimum, numAnzahlRaeume.Maximum);
    }

    private void UpdateRaumSummeLabel()
    {
        var sum = _raeume.Sum(r => r.Quadratmeter);
        lblRaumSumme.Text = $"Hinterlegte Räume: {_raeume.Count} | Summe Einzelräume: {sum:N2} m²";
    }

    private void btnSave_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtBezeichnung.Text))
        {
            MessageBox.Show(this, "Bitte geben Sie eine Bezeichnung für die Wohnung an.", "Eingabe unvollständig", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DialogResult = DialogResult.OK;
        Close();
    }

    private sealed record MieterChoice(int Id, string Label)
    {
        public override string ToString() => Label;
    }
}
