using ImmoManager.DataAccess.Abstractions;
using ImmoManager.Domain.Entities;
using ImmoManager.Logic.Exceptions;
using ImmoManager.Logic.Validation;

namespace ImmoManager.Logic.Services;

/// <summary>
/// Geschäftslogik für Wohnungen und deren Raumaufteilungen (SRP).
/// </summary>
public sealed class WohnungService : IWohnungService
{
    private readonly IWohnungRepository _wohnungRepository;
    private readonly IImmobilieRepository _immobilieRepository;
    private readonly IMieterRepository _mieterRepository;
    private readonly IValidator<Wohnung> _validator;

    public WohnungService(
        IWohnungRepository wohnungRepository,
        IImmobilieRepository immobilieRepository,
        IMieterRepository mieterRepository,
        IValidator<Wohnung> validator)
    {
        _wohnungRepository = wohnungRepository;
        _immobilieRepository = immobilieRepository;
        _mieterRepository = mieterRepository;
        _validator = validator;
    }

    public Task<IReadOnlyList<Wohnung>> GetAllAsync(CancellationToken cancellationToken = default) =>
        _wohnungRepository.GetAllAsync(cancellationToken);

    public Task<IReadOnlyList<Wohnung>> GetByImmobilieIdAsync(int immobilieId, CancellationToken cancellationToken = default) =>
        _wohnungRepository.GetByImmobilieIdAsync(immobilieId, cancellationToken);

    public Task<Wohnung?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        _wohnungRepository.GetByIdAsync(id, cancellationToken);

    public async Task<Wohnung> CreateAsync(Wohnung wohnung, CancellationToken cancellationToken = default)
    {
        Normalize(wohnung);
        EnsureValid(wohnung);
        await EnsureReferencesExistAsync(wohnung, cancellationToken).ConfigureAwait(false);

        var id = await _wohnungRepository.AddAsync(wohnung, cancellationToken).ConfigureAwait(false);
        wohnung.Id = id;
        return wohnung;
    }

    public async Task UpdateAsync(Wohnung wohnung, CancellationToken cancellationToken = default)
    {
        if (wohnung.Id <= 0)
        {
            throw new ValidationException("Ungültige Wohnungs-ID für die Aktualisierung.");
        }

        Normalize(wohnung);
        EnsureValid(wohnung);
        await EnsureReferencesExistAsync(wohnung, cancellationToken).ConfigureAwait(false);

        await _wohnungRepository.UpdateAsync(wohnung, cancellationToken).ConfigureAwait(false);
    }

    public Task DeleteAsync(int id, CancellationToken cancellationToken = default) =>
        _wohnungRepository.DeleteAsync(id, cancellationToken);

    private async Task EnsureReferencesExistAsync(Wohnung wohnung, CancellationToken cancellationToken)
    {
        var immobilie = await _immobilieRepository.GetByIdAsync(wohnung.ImmobilieId, cancellationToken).ConfigureAwait(false);
        if (immobilie is null)
        {
            throw new ValidationException($"Die referenzierte Immobilie (ID {wohnung.ImmobilieId}) existiert nicht.");
        }

        foreach (var mieterId in wohnung.MieterIds)
        {
            var mieter = await _mieterRepository.GetByIdAsync(mieterId, cancellationToken).ConfigureAwait(false);
            if (mieter is null)
            {
                throw new ValidationException($"Der referenzierte Mieter (ID {mieterId}) existiert nicht.");
            }
        }
    }

    private void EnsureValid(Wohnung wohnung)
    {
        var result = _validator.Validate(wohnung);
        if (!result.IsValid)
        {
            throw new ValidationException(result.Errors);
        }
    }

    private static void Normalize(Wohnung wohnung)
    {
        wohnung.Bezeichnung = wohnung.Bezeichnung.Trim();
        wohnung.Wohnflaeche = Math.Round(wohnung.Wohnflaeche, 2, MidpointRounding.AwayFromZero);

        if (wohnung.MieterIds.Count == 0 && wohnung.Mieter.Count > 0)
        {
            wohnung.MieterIds = wohnung.Mieter.Select(m => m.Id).Where(id => id > 0).Distinct().ToList();
        }
        else
        {
            wohnung.MieterIds = wohnung.MieterIds.Distinct().ToList();
        }

        foreach (var raum in wohnung.Raeume)
        {
            raum.Bezeichnung = raum.Bezeichnung.Trim();
            raum.Quadratmeter = Math.Round(raum.Quadratmeter, 2, MidpointRounding.AwayFromZero);
        }
    }
}
