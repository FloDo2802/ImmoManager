using ImmoManager.Domain.Entities;

namespace ImmoManager.Logic.Services;

public interface IMieterService
{
    Task<IReadOnlyList<Mieter>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Mieter?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Mieter> CreateAsync(Mieter mieter, CancellationToken cancellationToken = default);

    Task UpdateAsync(Mieter mieter, CancellationToken cancellationToken = default);

    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
