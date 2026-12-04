namespace ImmoManager.DataAccess.Abstractions;

/// <summary>
/// Initialisiert das jeweilige Backend beim Anwendungsstart (z. B. SQL-Schema anlegen, Health-Check oder Seed).
/// </summary>
public interface IDataStoreInitializer
{
    string ProviderName { get; }

    Task InitializeAsync(CancellationToken cancellationToken = default);
}
