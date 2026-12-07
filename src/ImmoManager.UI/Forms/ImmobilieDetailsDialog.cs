using ImmoManager.Domain.Entities;

namespace ImmoManager.UI.Forms;

/// <summary>
/// Detailansicht (eigenes Fenster) für alle Stammdaten und Kennzahlen einer Immobilie (SRP).
/// </summary>
public partial class ImmobilieDetailsDialog : Form
{
    public bool EditRequested { get; private set; }

    public bool DocumentsRequested { get; private set; }

    public ImmobilieDetailsDialog()
    {
        InitializeComponent();
    }

    public ImmobilieDetailsDialog(Immobilie immobilie)
        : this()
    {
        ArgumentNullException.ThrowIfNull(immobilie);

        Text = $"Immobilien-Details – {immobilie.Anzeigename}";
        lblHeader.Text = immobilie.Anzeigename;

        lblIdValue.Text = immobilie.Id.ToString();
        lblBezeichnungValue.Text = string.IsNullOrWhiteSpace(immobilie.Bezeichnung) ? "–" : immobilie.Bezeichnung;
        lblAdresseValue.Text = immobilie.Adresse;
        lblFlurnummerValue.Text = immobilie.Flurnummer;

        var vermietet = immobilie.Wohnungen.Count(w => w.IstVermietet);
        var gesamtflaeche = immobilie.Wohnungen.Sum(w => w.Wohnflaeche);
        var aktiveMieter = immobilie.Wohnungen
            .SelectMany(w => w.Mieter)
            .GroupBy(m => m.Id)
            .Select(g => g.First())
            .ToList();
        var gesamtmiete = aktiveMieter.Sum(m => m.Gesamtmiete);

        lblWohnungenValue.Text = $"{vermietet} / {immobilie.Wohnungen.Count}";
        lblGesamtflaecheValue.Text = $"{gesamtflaeche:N2} m²";
        lblGesamtmieteValue.Text = $"{gesamtmiete:C2} / Monat";

        gridWohnungen.DataSource = immobilie.Wohnungen.ToList();
    }

    private void btnEdit_Click(object? sender, EventArgs e)
    {
        EditRequested = true;
        DialogResult = DialogResult.OK;
        Close();
    }

    private void btnDokumente_Click(object? sender, EventArgs e)
    {
        DocumentsRequested = true;
        DialogResult = DialogResult.OK;
        Close();
    }
}
