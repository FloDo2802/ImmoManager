using ImmoManager.DataAccess.Abstractions;
using ImmoManager.Logic.Exceptions;
using ImmoManager.Logic.Models;

namespace ImmoManager.Logic.Services;

/// <summary>
/// Steuert die Zuordnung zwischen beliebig vielen Mietern und Wohnungen innerhalb der Immobilien sowie Portfolio-Auswertungen (SRP).
/// </summary>
public sealed class VermietungService : IVermietungService
{
    private readonly IImmobilieRepository _immobilieRepository;
    private readonly IWohnungRepository _wohnungRepository;
    private readonly IMieterRepository _mieterRepository;

    public VermietungService(
        IImmobilieRepository immobilieRepository,
        IWohnungRepository wohnungRepository,
        IMieterRepository mieterRepository)
    {
        _immobilieRepository = immobilieRepository;
        _wohnungRepository = wohnungRepository;
        _mieterRepository = mieterRepository;
    }

    public async Task SetMieterForWohnungAsync(int wohnungId, IReadOnlyCollection<int> mieterIds, CancellationToken cancellationToken = default)
    {
        var wohnung = await _wohnungRepository.GetByIdAsync(wohnungId, cancellationToken).ConfigureAwait(false);
        if (wohnung is null)
        {
            throw new ValidationException($"Die Wohnung (ID {wohnungId}) wurde nicht gefunden.");
        }

        var distinctIds = mieterIds.Distinct().ToList();
        foreach (var mieterId in distinctIds)
        {
            var mieter = await _mieterRepository.GetByIdAsync(mieterId, cancellationToken).ConfigureAwait(false);
            if (mieter is null)
            {
                throw new ValidationException($"Der Mieter (ID {mieterId}) wurde nicht gefunden.");
            }
        }

        await _wohnungRepository.SetMieterAsync(wohnungId, distinctIds, cancellationToken).ConfigureAwait(false);
    }

    public async Task AddMieterToWohnungAsync(int wohnungId, int mieterId, CancellationToken cancellationToken = default)
    {
        var wohnung = await _wohnungRepository.GetByIdAsync(wohnungId, cancellationToken).ConfigureAwait(false);
        if (wohnung is null)
        {
            throw new ValidationException($"Die Wohnung (ID {wohnungId}) wurde nicht gefunden.");
        }

        var updatedIds = wohnung.MieterIds.Append(mieterId).Distinct().ToList();
        await SetMieterForWohnungAsync(wohnungId, updatedIds, cancellationToken).ConfigureAwait(false);
    }

    public async Task RemoveMieterFromWohnungAsync(int wohnungId, int mieterId, CancellationToken cancellationToken = default)
    {
        var wohnung = await _wohnungRepository.GetByIdAsync(wohnungId, cancellationToken).ConfigureAwait(false);
        if (wohnung is null)
        {
            throw new ValidationException($"Die Wohnung (ID {wohnungId}) wurde nicht gefunden.");
        }

        var updatedIds = wohnung.MieterIds.Where(id => id != mieterId).ToList();
        await _wohnungRepository.SetMieterAsync(wohnungId, updatedIds, cancellationToken).ConfigureAwait(false);
    }

    public async Task ClearMieterFromWohnungAsync(int wohnungId, CancellationToken cancellationToken = default)
    {
        var wohnung = await _wohnungRepository.GetByIdAsync(wohnungId, cancellationToken).ConfigureAwait(false);
        if (wohnung is null)
        {
            throw new ValidationException($"Die Wohnung (ID {wohnungId}) wurde nicht gefunden.");
        }

        await _wohnungRepository.SetMieterAsync(wohnungId, [], cancellationToken).ConfigureAwait(false);
    }

    public async Task<IReadOnlyList<VermietungsUebersichtItem>> GetVermietungsUebersichtAsync(CancellationToken cancellationToken = default)
    {
        var immobilien = await _immobilieRepository.GetAllAsync(cancellationToken).ConfigureAwait(false);
        var wohnungen = await _wohnungRepository.GetAllAsync(cancellationToken).ConfigureAwait(false);
        var immoById = immobilien.ToDictionary(i => i.Id);

        var items = new List<VermietungsUebersichtItem>(wohnungen.Count);
        foreach (var wohnung in wohnungen)
        {
            if (immoById.TryGetValue(wohnung.ImmobilieId, out var immobilie))
            {
                items.Add(new VermietungsUebersichtItem
                {
                    Immobilie = immobilie,
                    Wohnung = wohnung
                });
            }
        }

        return items;
    }

    public async Task<VermietungsKennzahlen> GetKennzahlenAsync(CancellationToken cancellationToken = default)
    {
        var immobilien = await _immobilieRepository.GetAllAsync(cancellationToken).ConfigureAwait(false);
        var wohnungen = await _wohnungRepository.GetAllAsync(cancellationToken).ConfigureAwait(false);
        var mieter = await _mieterRepository.GetAllAsync(cancellationToken).ConfigureAwait(false);

        var vermietete = wohnungen.Where(w => w.IstVermietet).ToList();
        var aktiveMieter = vermietete
            .SelectMany(w => w.Mieter)
            .GroupBy(m => m.Id)
            .Select(g => g.First())
            .ToList();

        return new VermietungsKennzahlen
        {
            AnzahlImmobilien = immobilien.Count,
            AnzahlWohnungen = wohnungen.Count,
            VermieteteWohnungen = vermietete.Count,
            AnzahlMieter = mieter.Count,
            SummeGrundmiete = aktiveMieter.Sum(m => m.Grundmiete),
            SummeNebenkosten = aktiveMieter.Sum(m => m.Nebenkosten),
            SummeKautionen = aktiveMieter.Sum(m => m.BezahlteKaution)
        };
    }
}
