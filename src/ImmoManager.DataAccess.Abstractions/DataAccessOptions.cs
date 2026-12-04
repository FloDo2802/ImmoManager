namespace ImmoManager.DataAccess.Abstractions;

/// <summary>
/// Konfigurationsoptionen zur Auswahl und Parametrisierung des austauschbaren Daten-Backends.
/// </summary>
public sealed class DataAccessOptions
{
    public const string SectionName = "DataAccess";

    /// <summary>
    /// Name des aktiven Providers, z. B. "Sqlite" oder "InMemory" (erweiterbar z. B. auf "MySql", "PostgreSql" oder "RestApi").
    /// </summary>
    public string Provider { get; set; } = "Sqlite";

    /// <summary>
    /// Verbindungszeichenfolge (oder Basis-URL bei einem Web-Host-Backend).
    /// </summary>
    public string ConnectionString { get; set; } = string.Empty;

    /// <summary>
    /// Legt fest, ob beim Initialisieren (z. B. im InMemory-Modus) Beispieldaten angelegt werden.
    /// </summary>
    public bool SeedDemoData { get; set; } = true;
}
