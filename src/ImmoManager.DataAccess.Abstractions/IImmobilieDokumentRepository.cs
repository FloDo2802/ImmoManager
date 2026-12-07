using ImmoManager.Domain.Entities;

namespace ImmoManager.DataAccess.Abstractions;

/// <summary>
/// Backend-unabhängiger Vertrag für den Datenzugriff auf Dokumente einer Immobilie.
/// </summary>
public interface IImmobilieDokumentRepository
{
    /// <summary>
    /// Liefert alle Dokument-Metadaten zu einer Immobilie (ohne zwingendes Laden großer Binärinhalte).
    /// </summary>
    Task<IReadOnlyList<ImmobilieDokument>> GetByImmobilieIdAsync(int immobilieId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Liefert ein einzelnes Dokument inklusive vollständigem Dateiinhalt.
    /// </summary>
    Task<ImmobilieDokument?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<int> AddAsync(ImmobilieDokument dokument, CancellationToken cancellationToken = default);

    Task UpdateAsync(ImmobilieDokument dokument, CancellationToken cancellationToken = default);

    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
