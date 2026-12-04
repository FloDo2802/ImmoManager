using ImmoManager.Domain.Entities;

namespace ImmoManager.DataAccess.Abstractions;

/// <summary>
/// Backend-unabhängiger Vertrag für den Datenzugriff auf Wohnungen inkl. Raumaufteilung und m:n-Mieter-Verknüpfung.
/// </summary>
public interface IWohnungRepository
{
    Task<IReadOnlyList<Wohnung>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Wohnung>> GetByImmobilieIdAsync(int immobilieId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Wohnung>> GetByMieterIdAsync(int mieterId, CancellationToken cancellationToken = default);

    Task<Wohnung?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<int> AddAsync(Wohnung wohnung, CancellationToken cancellationToken = default);

    Task UpdateAsync(Wohnung wohnung, CancellationToken cancellationToken = default);

    Task DeleteAsync(int id, CancellationToken cancellationToken = default);

    Task SetMieterAsync(int wohnungId, IReadOnlyCollection<int> mieterIds, CancellationToken cancellationToken = default);
}
