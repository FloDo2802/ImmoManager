using ImmoManager.Domain.Entities;

namespace ImmoManager.UI.Forms;

/// <summary>
/// Modaler Dialog zum Verknüpfen oder Lösen eines oder mehrerer Mieter mit einer Wohnung (SRP).
/// </summary>
public partial class MieterZuweisenDialog : Form
{
    public IReadOnlyList<int> SelectedMieterIds => clbMieter.CheckedItems
        .OfType<MieterChoice>()
        .Select(c => c.Mieter.Id)
        .ToList();

    public MieterZuweisenDialog()
    {
        InitializeComponent();
    }

    public MieterZuweisenDialog(string immobilieLabel, Wohnung wohnung, IReadOnlyList<Mieter> alleMieter)
        : this()
    {
        lblHeader.Text =
            $"Immobilie: {immobilieLabel}{Environment.NewLine}" +
            $"Wohnung: {wohnung.Bezeichnung} ({wohnung.Wohnflaeche:N2} m², {wohnung.AnzahlRaeume} Räume)";

        var assignedIds = wohnung.MieterIds.ToHashSet();

        clbMieter.ItemCheck -= clbMieter_ItemCheck;
        clbMieter.Items.Clear();
        foreach (var mieter in alleMieter)
        {
            var choice = new MieterChoice(
                mieter,
                $"{mieter.VollstaendigerName} ({mieter.Alter} J., Tel.: {mieter.Telefonnummer}, Gesamtmiete: {mieter.Gesamtmiete:C2})");
            clbMieter.Items.Add(choice, assignedIds.Contains(mieter.Id));
        }
        clbMieter.ItemCheck += clbMieter_ItemCheck;

        UpdatePreview(GetCheckedMieter());
    }

    private void clbMieter_ItemCheck(object? sender, ItemCheckEventArgs e)
    {
        var selected = GetCheckedMieter(e.Index, e.NewValue);
        UpdatePreview(selected);
    }

    private void btnClearSelection_Click(object? sender, EventArgs e)
    {
        clbMieter.ItemCheck -= clbMieter_ItemCheck;
        for (var i = 0; i < clbMieter.Items.Count; i++)
        {
            clbMieter.SetItemChecked(i, false);
        }
        clbMieter.ItemCheck += clbMieter_ItemCheck;

        UpdatePreview([]);
    }

    private List<Mieter> GetCheckedMieter(int? pendingIndex = null, CheckState? pendingState = null)
    {
        var result = new List<Mieter>();

        for (var i = 0; i < clbMieter.Items.Count; i++)
        {
            if (clbMieter.Items[i] is not MieterChoice choice)
            {
                continue;
            }

            var isChecked = pendingIndex == i
                ? pendingState == CheckState.Checked
                : clbMieter.GetItemChecked(i);

            if (isChecked)
            {
                result.Add(choice.Mieter);
            }
        }

        return result;
    }

    private void UpdatePreview(IReadOnlyList<Mieter> selectedMieter)
    {
        lblMieterCaption.Text = $"Mieter auswählen (aktuell ausgewählt: {selectedMieter.Count}):";

        if (selectedMieter.Count == 0)
        {
            lblDetails.Text = "Es ist kein Mieter ausgewählt. Die Wohnung wird als frei gespeichert.";
            return;
        }

        var namen = string.Join(", ", selectedMieter.Select(m => m.VollstaendigerName));
        var summeGrundmiete = selectedMieter.Sum(m => m.Grundmiete);
        var summeNebenkosten = selectedMieter.Sum(m => m.Nebenkosten);
        var summeGesamt = selectedMieter.Sum(m => m.Gesamtmiete);
        var summeKaution = selectedMieter.Sum(m => m.BezahlteKaution);

        lblDetails.Text =
            $"Ausgewählte Mieter ({selectedMieter.Count}): {namen}{Environment.NewLine}" +
            $"Summe Grundmiete: {summeGrundmiete:C2} | Summe Nebenkosten: {summeNebenkosten:C2}{Environment.NewLine}" +
            $"Summe Gesamtmiete: {summeGesamt:C2} / Monat{Environment.NewLine}" +
            $"Summe bezahlte Kautionen: {summeKaution:C2}";
    }

    private sealed record MieterChoice(Mieter Mieter, string Label)
    {
        public override string ToString() => Label;
    }
}
