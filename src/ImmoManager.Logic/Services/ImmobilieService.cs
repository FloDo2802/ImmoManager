using ImmoManager.DataAccess.Abstractions;
using ImmoManager.Domain.Entities;
using ImmoManager.Logic.Exceptions;
using ImmoManager.Logic.Validation;

namespace ImmoManager.Logic.Services;

/// <summary>
/// Geschäftslogik für Immobilien (SRP: Verwaltung und Validierung von Immobilien-Stammdaten).
/// </summary>
public sealed class ImmobilieService : IImmobilieService
{
    private readonly IImmobilieRepository _immobilieRepository;
    private readonly IWohnungRepository _wohnungRepository;
    private readonly IValidator<Immobilie> _validator;

    public ImmobilieService(
        IImmobilieRepository immobilieRepository,
        IWohnungRepository wohnungRepository,
        IValidator<Immobilie> validator)
    {
        _immobilieRepository = immobilieRepository;
        _wohnungRepository = wohnungRepository;
        _validator = validator;
    }

    public Task<IReadOnlyList<Immobilie>> GetAllAsync(CancellationToken cancellationToken = default) =>
        _immobilieRepository.GetAllAsync(cancellationToken);

    public async Task<IReadOnlyList<Immobilie>> GetAllWithWohnungenAsync(CancellationToken cancellationToken = default)
    {
        var immobilien = await _immobilieRepository.GetAllAsync(cancellationToken).ConfigureAwait(false);
        var wohnungen = await _wohnungRepository.GetAllAsync(cancellationToken).ConfigureAwait(false);

        var lookup = wohnungen.ToLookup(w => w.ImmobilieId);
        foreach (var immobilie in immobilien)
        {
            immobilie.Wohnungen = lookup[immobilie.Id].ToList();
        }

        return immobilien;
    }

    public Task<Immobilie?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        _immobilieRepository.GetByIdAsync(id, cancellationToken);

    public async Task<Immobilie> CreateAsync(Immobilie immobilie, CancellationToken cancellationToken = default)
    {
        Normalize(immobilie);
        EnsureValid(immobilie);

        var id = await _immobilieRepository.AddAsync(immobilie, cancellationToken).ConfigureAwait(false);
        immobilie.Id = id;
        return immobilie;
    }

    public async Task UpdateAsync(Immobilie immobilie, CancellationToken cancellationToken = default)
    {
        if (immobilie.Id <= 0)
        {
            throw new ValidationException("Ungültige Immobilien-ID für die Aktualisierung.");
        }

        Normalize(immobilie);
        EnsureValid(immobilie);

        await _immobilieRepository.UpdateAsync(immobilie, cancellationToken).ConfigureAwait(false);
    }

    public Task DeleteAsync(int id, CancellationToken cancellationToken = default) =>
        _immobilieRepository.DeleteAsync(id, cancellationToken);

    private void EnsureValid(Immobilie immobilie)
    {
        var result = _validator.Validate(immobilie);
        if (!result.IsValid)
        {
            throw new ValidationException(result.Errors);
        }
    }

    private static void Normalize(Immobilie immobilie)
    {
        immobilie.Bezeichnung = immobilie.Bezeichnung.Trim();
        immobilie.Adresse = immobilie.Adresse.Trim();
        immobilie.Flurnummer = immobilie.Flurnummer.Trim();
    }
}
