using ImmoManager.Domain.Entities;

namespace ImmoManager.Logic.Services;

public interface IWohnungService
{
    Task<IReadOnlyList<Wohnung>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Wohnung>> GetByImmobilieIdAsync(int immobilieId, CancellationToken cancellationToken = default);

    Task<Wohnung?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Wohnung> CreateAsync(Wohnung wohnung, CancellationToken cancellationToken = default);

    Task UpdateAsync(Wohnung wohnung, CancellationToken cancellationToken = default);

    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
