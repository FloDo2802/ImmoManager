using ImmoManager.Logic.Models;

namespace ImmoManager.Logic.Services;

/// <summary>
/// Dedizierter Service für die m:n-Verknüpfung zwischen Mietern und Wohnungen sowie Vermietungskennzahlen (SRP).
/// </summary>
public interface IVermietungService
{
    Task SetMieterForWohnungAsync(int wohnungId, IReadOnlyCollection<int> mieterIds, CancellationToken cancellationToken = default);

    Task AddMieterToWohnungAsync(int wohnungId, int mieterId, CancellationToken cancellationToken = default);

    Task RemoveMieterFromWohnungAsync(int wohnungId, int mieterId, CancellationToken cancellationToken = default);

    Task ClearMieterFromWohnungAsync(int wohnungId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<VermietungsUebersichtItem>> GetVermietungsUebersichtAsync(CancellationToken cancellationToken = default);

    Task<VermietungsKennzahlen> GetKennzahlenAsync(CancellationToken cancellationToken = default);
}
