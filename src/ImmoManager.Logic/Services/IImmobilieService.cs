using ImmoManager.Domain.Entities;

namespace ImmoManager.Logic.Services;

public interface IImmobilieService
{
    Task<IReadOnlyList<Immobilie>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Immobilie>> GetAllWithWohnungenAsync(CancellationToken cancellationToken = default);

    Task<Immobilie?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Immobilie> CreateAsync(Immobilie immobilie, CancellationToken cancellationToken = default);

    Task UpdateAsync(Immobilie immobilie, CancellationToken cancellationToken = default);

    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
