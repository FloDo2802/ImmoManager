using ImmoManager.Domain.Entities;

namespace ImmoManager.Logic.Models;

/// <summary>
/// Projektion einer Wohnung inklusive Immobilie und optionalem Mieter für die Vermietungsübersicht.
/// </summary>
public sealed class VermietungsUebersichtItem
{
    public required Immobilie Immobilie { get; init; }

    public required Wohnung Wohnung { get; init; }

    public IReadOnlyList<Mieter> Mieter => Wohnung.Mieter;

    public bool IstVermietet => Wohnung.IstVermietet;
}

/// <summary>
/// Aggregierte Kennzahlen über das gesamte Immobilienportfolio.
/// </summary>
public sealed class VermietungsKennzahlen
{
    public int AnzahlImmobilien { get; init; }

    public int AnzahlWohnungen { get; init; }

    public int VermieteteWohnungen { get; init; }

    public int FreieWohnungen => AnzahlWohnungen - VermieteteWohnungen;

    public int AnzahlMieter { get; init; }

    public decimal SummeGrundmiete { get; init; }

    public decimal SummeNebenkosten { get; init; }

    public decimal SummeGesamtmiete => SummeGrundmiete + SummeNebenkosten;

    public decimal SummeKautionen { get; init; }
}
