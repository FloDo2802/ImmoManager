using ImmoManager.Domain.Entities;

namespace ImmoManager.UI.Forms;

/// <summary>
/// Modaler Dialog zum Anlegen und Bearbeiten eines Mieters inkl. Mietaufschlüsselung und Kaution (SRP).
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
        BezahlteKaution = numKaution.Value
    };

    public MieterDialog()
    {
        InitializeComponent();
        Text = "Neuen Mieter anlegen";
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

        DialogResult = DialogResult.OK;
        Close();
    }
}
