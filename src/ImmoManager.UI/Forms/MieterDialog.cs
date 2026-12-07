using ImmoManager.Domain.Entities;

namespace ImmoManager.UI.Forms;

/// <summary>
/// Modaler Dialog zum Anlegen und Bearbeiten eines Mieters inkl. Mietaufschlüsselung, Kaution sowie Ein- und Auszugsdatum (SRP).
/// </summary>
public partial class MieterDialog : Form
{
    private readonly int _id;

    public Mieter ResultMieter => new()
    {
        Id = _id,
        Vorname = txtVorname.Text.Trim(),
        Nachname = txtNachname.Text.Trim(),
        Alter = (int)numAlter.Value,
        Telefonnummer = txtTelefon.Text.Trim(),
        Grundmiete = numGrundmiete.Value,
        Nebenkosten = numNebenkosten.Value,
        BezahlteKaution = numKaution.Value,
        Einzugsdatum = dtpEinzugsdatum.Value.Date,
        Auszugsdatum = dtpAuszugsdatum.Checked ? dtpAuszugsdatum.Value.Date : null
    };

    public MieterDialog()
    {
        InitializeComponent();
        Text = "Neuen Mieter anlegen";
        dtpEinzugsdatum.Value = DateTime.Today;
        dtpAuszugsdatum.Value = DateTime.Today;
        dtpAuszugsdatum.Checked = false;
        UpdateGesamtmiete();
    }

    public MieterDialog(Mieter? existing)
        : this()
    {
        _id = existing?.Id ?? 0;
        Text = existing is null ? "Neuen Mieter anlegen" : "Mieter bearbeiten";

        if (existing is not null)
        {
            txtVorname.Text = existing.Vorname;
            txtNachname.Text = existing.Nachname;
            numAlter.Value = Math.Clamp(existing.Alter, numAlter.Minimum, numAlter.Maximum);
            txtTelefon.Text = existing.Telefonnummer;
            numGrundmiete.Value = Math.Clamp(existing.Grundmiete, numGrundmiete.Minimum, numGrundmiete.Maximum);
            numNebenkosten.Value = Math.Clamp(existing.Nebenkosten, numNebenkosten.Minimum, numNebenkosten.Maximum);
            numKaution.Value = Math.Clamp(existing.BezahlteKaution, numKaution.Minimum, numKaution.Maximum);
            dtpEinzugsdatum.Value = ClampDate(existing.Einzugsdatum, dtpEinzugsdatum);

            if (existing.Auszugsdatum.HasValue)
            {
                dtpAuszugsdatum.Value = ClampDate(existing.Auszugsdatum.Value, dtpAuszugsdatum);
                dtpAuszugsdatum.Checked = true;
            }
            else
            {
                dtpAuszugsdatum.Value = dtpEinzugsdatum.Value;
                dtpAuszugsdatum.Checked = false;
            }
        }

        UpdateGesamtmiete();
    }

    private void RentValueChanged(object? sender, EventArgs e)
    {
        UpdateGesamtmiete();
    }

    private void UpdateGesamtmiete()
    {
        var total = numGrundmiete.Value + numNebenkosten.Value;
        lblGesamtmieteWert.Text = $"{total:C2} / Monat";
    }

    private static DateTime ClampDate(DateTime value, DateTimePicker picker)
    {
        if (value < picker.MinDate) return picker.MinDate;
        if (value > picker.MaxDate) return picker.MaxDate;
        return value.Date;
    }

    private void btnSave_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtVorname.Text)
            || string.IsNullOrWhiteSpace(txtNachname.Text)
            || string.IsNullOrWhiteSpace(txtTelefon.Text))
        {
            MessageBox.Show(
                this,
                "Bitte füllen Sie Vorname, Nachname und Telefonnummer aus.",
                "Eingabe unvollständig",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        if (dtpAuszugsdatum.Checked && dtpAuszugsdatum.Value.Date < dtpEinzugsdatum.Value.Date)
        {
            MessageBox.Show(
                this,
                "Das Auszugsdatum darf nicht vor dem Einzugsdatum liegen.",
                "Ungültiger Zeitraum",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        DialogResult = DialogResult.OK;
        Close();
    }
}
