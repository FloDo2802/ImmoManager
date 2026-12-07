using ImmoManager.DataAccess.Abstractions;
using ImmoManager.Domain.Entities;
using ImmoManager.Logic.Exceptions;
using ImmoManager.Logic.Validation;

namespace ImmoManager.Logic.Services;

/// <summary>
/// Geschäftslogik für Mieter (SRP: Verwaltung und Validierung von Mieter-Stammdaten).
/// </summary>
public sealed class MieterService : IMieterService
{
    private readonly IMieterRepository _mieterRepository;
    private readonly IValidator<Mieter> _validator;

    public MieterService(IMieterRepository mieterRepository, IValidator<Mieter> validator)
    {
        _mieterRepository = mieterRepository;
        _validator = validator;
    }

    public Task<IReadOnlyList<Mieter>> GetAllAsync(CancellationToken cancellationToken = default) =>
        _mieterRepository.GetAllAsync(cancellationToken);

    public Task<Mieter?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        _mieterRepository.GetByIdAsync(id, cancellationToken);

    public async Task<Mieter> CreateAsync(Mieter mieter, CancellationToken cancellationToken = default)
    {
        Normalize(mieter);
        EnsureValid(mieter);

        var id = await _mieterRepository.AddAsync(mieter, cancellationToken).ConfigureAwait(false);
        mieter.Id = id;
        return mieter;
    }

    public async Task UpdateAsync(Mieter mieter, CancellationToken cancellationToken = default)
    {
        if (mieter.Id <= 0)
        {
            throw new ValidationException("Ungültige Mieter-ID für die Aktualisierung.");
        }

        Normalize(mieter);
        EnsureValid(mieter);

        await _mieterRepository.UpdateAsync(mieter, cancellationToken).ConfigureAwait(false);
    }

    public Task DeleteAsync(int id, CancellationToken cancellationToken = default) =>
        _mieterRepository.DeleteAsync(id, cancellationToken);

    private void EnsureValid(Mieter mieter)
    {
        var result = _validator.Validate(mieter);
        if (!result.IsValid)
        {
            throw new ValidationException(result.Errors);
        }
    }

    private static void Normalize(Mieter mieter)
    {
        mieter.Vorname = mieter.Vorname.Trim();
        mieter.Nachname = mieter.Nachname.Trim();
        mieter.Telefonnummer = mieter.Telefonnummer.Trim();
        mieter.Grundmiete = Math.Round(mieter.Grundmiete, 2, MidpointRounding.AwayFromZero);
        mieter.Nebenkosten = Math.Round(mieter.Nebenkosten, 2, MidpointRounding.AwayFromZero);
        mieter.BezahlteKaution = Math.Round(mieter.BezahlteKaution, 2, MidpointRounding.AwayFromZero);
        mieter.Einzugsdatum = mieter.Einzugsdatum.Date;
        mieter.Auszugsdatum = mieter.Auszugsdatum?.Date;
    }
}
