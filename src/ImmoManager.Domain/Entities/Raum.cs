namespace ImmoManager.Domain.Entities;

/// <summary>
/// Repräsentiert einen einzelnen Raum einer Wohnung mit seiner Quadratmeterangabe.
/// </summary>
public sealed class Raum
{
    public int Id { get; set; }

    public int WohnungId { get; set; }

    /// <summary>
    /// Bezeichnung des Raums (z. B. "Wohnzimmer", "Küche", "Bad").
    /// </summary>
    public string Bezeichnung { get; set; } = string.Empty;

    /// <summary>
    /// Fläche des Raums in Quadratmetern.
    /// </summary>
    public decimal Quadratmeter { get; set; }
}
