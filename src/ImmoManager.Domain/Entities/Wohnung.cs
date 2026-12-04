namespace ImmoManager.Domain.Entities;

/// <summary>
/// Repräsentiert eine Wohnung innerhalb einer Immobilie inklusive Raumaufteilung und beliebig vieler verknüpfter Mieter.
/// </summary>
public sealed class Wohnung
{
    public int Id { get; set; }

    public int ImmobilieId { get; set; }

    /// <summary>
    /// Bezeichnung der Wohneinheit (z. B. "EG links", "Whg. 2").
    /// </summary>
    public string Bezeichnung { get; set; } = string.Empty;

    /// <summary>
    /// Fremdschlüssel-IDs aller zugewiesenen Mieter (m:n-Beziehung).
    /// </summary>
    public List<int> MieterIds { get; set; } = [];

    /// <summary>
    /// Geladene Referenzen auf alle zugewiesenen Mieter.
    /// </summary>
    public List<Mieter> Mieter { get; set; } = [];

    /// <summary>
    /// Gesamte Wohnfläche in Quadratmetern.
    /// </summary>
    public decimal Wohnflaeche { get; set; }

    /// <summary>
    /// Anzahl der Räume in der Wohnung.
    /// </summary>
    public int AnzahlRaeume { get; set; }

    /// <summary>
    /// Einzelne Räume mit ihren jeweiligen Quadratmeterangaben.
    /// </summary>
    public List<Raum> Raeume { get; set; } = [];

    /// <summary>
    /// Summe der Quadratmeter aller hinterlegten Einzelräume.
    /// </summary>
    public decimal BerechneteRaumflaeche => Raeume.Sum(r => r.Quadratmeter);

    public bool IstVermietet => Mieter.Count > 0 || MieterIds.Count > 0;

    public decimal SummeGrundmiete => Mieter.Sum(m => m.Grundmiete);

    public decimal SummeNebenkosten => Mieter.Sum(m => m.Nebenkosten);

    public decimal SummeGesamtmiete => Mieter.Sum(m => m.Gesamtmiete);

    public decimal SummeKaution => Mieter.Sum(m => m.BezahlteKaution);

    public string MieterAnzeige =>
        Mieter.Count == 0
            ? "(Frei)"
            : string.Join(", ", Mieter.Select(m => m.VollstaendigerName));
}
