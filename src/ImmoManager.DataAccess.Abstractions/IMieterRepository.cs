using ImmoManager.Domain.Entities;

namespace ImmoManager.DataAccess.Abstractions;

/// <summary>
/// Backend-unabhängiger Vertrag für den Datenzugriff auf Mieter.
/// </summary>
public interface IMieterRepository
{
    Task<IReadOnlyList<Mieter>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Mieter?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<int> AddAsync(Mieter mieter, CancellationToken cancellationToken = default);

    Task UpdateAsync(Mieter mieter, CancellationToken cancellationToken = default);

    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
