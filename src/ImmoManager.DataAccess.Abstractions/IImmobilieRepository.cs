using ImmoManager.Domain.Entities;

namespace ImmoManager.DataAccess.Abstractions;

/// <summary>
/// Backend-unabhängiger Vertrag für den Datenzugriff auf Immobilien.
/// </summary>
public interface IImmobilieRepository
{
    Task<IReadOnlyList<Immobilie>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Immobilie?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<int> AddAsync(Immobilie immobilie, CancellationToken cancellationToken = default);

    Task UpdateAsync(Immobilie immobilie, CancellationToken cancellationToken = default);

    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
