using ImmoManager.Domain.Entities;

namespace ImmoManager.Logic.Services;

/// <summary>
/// Geschäftslogik für Dokumente einer Immobilie (SRP).
/// </summary>
public interface IImmobilieDokumentService
{
    Task<IReadOnlyList<ImmobilieDokument>> GetByImmobilieIdAsync(int immobilieId, CancellationToken cancellationToken = default);

    Task<ImmobilieDokument?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<ImmobilieDokument> CreateAsync(ImmobilieDokument dokument, CancellationToken cancellationToken = default);

    Task UpdateAsync(ImmobilieDokument dokument, CancellationToken cancellationToken = default);

    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
