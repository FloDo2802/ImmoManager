using ImmoManager.Domain.Entities;

namespace ImmoManager.UI.Forms;

/// <summary>
/// Modaler Dialog zum Anlegen und Bearbeiten einer Immobilie (SRP).
/// </summary>
public partial class ImmobilieDialog : Form
{
    private readonly int _id;

    public Immobilie ResultImmobilie => new()
    {
        Id = _id,
        Bezeichnung = txtBezeichnung.Text.Trim(),
        Adresse = txtAdresse.Text.Trim(),
        Flurnummer = txtFlurnummer.Text.Trim()
    };

    public ImmobilieDialog()
    {
        InitializeComponent();
        Text = "Neue Immobilie anlegen";
    }

    public ImmobilieDialog(Immobilie? existing)
        : this()
    {
        _id = existing?.Id ?? 0;
        Text = existing is null ? "Neue Immobilie anlegen" : "Immobilie bearbeiten";

        if (existing is not null)
        {
            txtBezeichnung.Text = existing.Bezeichnung;
            txtAdresse.Text = existing.Adresse;
            txtFlurnummer.Text = existing.Flurnummer;
        }
    }

    private void btnSave_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtAdresse.Text) || string.IsNullOrWhiteSpace(txtFlurnummer.Text))
        {
            MessageBox.Show(
                this,
                "Bitte geben Sie mindestens eine Adresse und eine Flurnummer an.",
                "Eingabe unvollständig",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        DialogResult = DialogResult.OK;
        Close();
    }
}
