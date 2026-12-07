using ImmoManager.Domain.Entities;
using ImmoManager.Logic.Validation;

namespace ImmoManager.UI.Forms;

/// <summary>
/// Modaler Dialog zum Hinzufügen und Bearbeiten eines Immobilien-Dokuments (PDF, Excel, Word) (SRP).
/// </summary>
public partial class DokumentDialog : Form
{
    private readonly int _id;
    private readonly int _immobilieId;
    private readonly DateTime _hinzugefuegtAm;
    private byte[] _selectedFileBytes = [];

    public ImmobilieDokument ResultDokument => new()
    {
        Id = _id,
        ImmobilieId = _immobilieId,
        Typ = GetSelectedTyp(),
        Bezeichnung = txtBezeichnung.Text.Trim(),
        Dateiname = txtDateiname.Text.Trim(),
        Dateiendung = Path.GetExtension(txtDateiname.Text.Trim()).ToLowerInvariant(),
        Dateiinhalt = _selectedFileBytes,
        BetragOhneMwst = chkOhneMwst.Checked ? numBetragOhneMwst.Value : null,
        BetragInklMwst = numBetragInklMwst.Value,
        HinzugefuegtAm = _hinzugefuegtAm
    };

    public DokumentDialog()
    {
        InitializeComponent();
        cmbTyp.SelectedIndex = 0;
        _hinzugefuegtAm = DateTime.Now;
    }

    public DokumentDialog(int immobilieId, string immobilieAnzeigename, ImmobilieDokument? existing = null)
        : this()
    {
        _id = existing?.Id ?? 0;
        _immobilieId = immobilieId;
        _hinzugefuegtAm = existing?.HinzugefuegtAm ?? DateTime.Now;

        Text = existing is null
            ? $"Neues Dokument hinzufügen – {immobilieAnzeigename}"
            : $"Dokument bearbeiten – {immobilieAnzeigename}";

        if (existing is not null)
        {
            cmbTyp.SelectedIndex = existing.Typ switch
            {
                DokumentTyp.Rechnung => 0,
                DokumentTyp.Grundsteuer => 1,
                _ => 2
            };
            txtBezeichnung.Text = existing.Bezeichnung;
            txtDateiname.Text = existing.Dateiname;

            if (existing.BetragOhneMwst.HasValue)
            {
                chkOhneMwst.Checked = true;
                numBetragOhneMwst.Value = Math.Clamp(existing.BetragOhneMwst.Value, numBetragOhneMwst.Minimum, numBetragOhneMwst.Maximum);
            }
            else
            {
                chkOhneMwst.Checked = false;
            }

            numBetragInklMwst.Value = Math.Clamp(existing.BetragInklMwst, numBetragInklMwst.Minimum, numBetragInklMwst.Maximum);
        }
    }

    private DokumentTyp GetSelectedTyp() => cmbTyp.SelectedIndex switch
    {
        0 => DokumentTyp.Rechnung,
        1 => DokumentTyp.Grundsteuer,
        _ => DokumentTyp.Sonstiges
    };

    private void chkOhneMwst_CheckedChanged(object? sender, EventArgs e)
    {
        numBetragOhneMwst.Enabled = chkOhneMwst.Checked;
    }

    private void btnDateiWaehlen_Click(object? sender, EventArgs e)
    {
        if (openFileDialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        var filePath = openFileDialog.FileName;
        var extension = Path.GetExtension(filePath);
        if (!ImmobilieDokumentValidator.ErlaubteDateiendungen.Contains(extension))
        {
            MessageBox.Show(
                this,
                "Es werden ausschließlich PDF-, Excel- (.xls, .xlsx) und Word-Dateien (.doc, .docx) unterstützt.",
                "Dateiformat nicht unterstützt",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        try
        {
            _selectedFileBytes = File.ReadAllBytes(filePath);
            txtDateiname.Text = Path.GetFileName(filePath);

            if (string.IsNullOrWhiteSpace(txtBezeichnung.Text))
            {
                txtBezeichnung.Text = Path.GetFileNameWithoutExtension(filePath);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                this,
                $"Die Datei konnte nicht gelesen werden:{Environment.NewLine}{ex.Message}",
                "Fehler beim Lesen",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void btnSave_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtBezeichnung.Text))
        {
            MessageBox.Show(this, "Bitte geben Sie eine Bezeichnung für das Dokument an.", "Eingabe unvollständig", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtBezeichnung.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(txtDateiname.Text) || (_id == 0 && _selectedFileBytes.Length == 0))
        {
            MessageBox.Show(this, "Bitte wählen Sie eine PDF-, Excel- oder Word-Datei aus.", "Datei fehlt", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (chkOhneMwst.Checked && numBetragInklMwst.Value < numBetragOhneMwst.Value)
        {
            MessageBox.Show(
                this,
                "Der Betrag inkl. MwSt. darf nicht kleiner als der Betrag ohne MwSt. sein.",
                "Ungültige Beträge",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        DialogResult = DialogResult.OK;
        Close();
    }
}
