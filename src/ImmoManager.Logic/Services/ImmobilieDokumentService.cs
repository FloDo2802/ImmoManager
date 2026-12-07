using ImmoManager.DataAccess.Abstractions;
using ImmoManager.Domain.Entities;
using ImmoManager.Logic.Exceptions;
using ImmoManager.Logic.Validation;

namespace ImmoManager.Logic.Services;

/// <summary>
/// Verwaltet Dokumente (PDF, Excel, Word) einer Immobilie inkl. Typ, Bezeichnung und Beträgen (SRP).
/// </summary>
public sealed class ImmobilieDokumentService : IImmobilieDokumentService
{
    private readonly IImmobilieDokumentRepository _dokumentRepository;
    private readonly IImmobilieRepository _immobilieRepository;
    private readonly IValidator<ImmobilieDokument> _validator;

    public ImmobilieDokumentService(
        IImmobilieDokumentRepository dokumentRepository,
        IImmobilieRepository immobilieRepository,
        IValidator<ImmobilieDokument> validator)
    {
        _dokumentRepository = dokumentRepository;
        _immobilieRepository = immobilieRepository;
        _validator = validator;
    }

    public Task<IReadOnlyList<ImmobilieDokument>> GetByImmobilieIdAsync(int immobilieId, CancellationToken cancellationToken = default) =>
        _dokumentRepository.GetByImmobilieIdAsync(immobilieId, cancellationToken);

    public Task<ImmobilieDokument?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        _dokumentRepository.GetByIdAsync(id, cancellationToken);

    public async Task<ImmobilieDokument> CreateAsync(ImmobilieDokument dokument, CancellationToken cancellationToken = default)
    {
        Normalize(dokument);
        EnsureValid(dokument);
        await EnsureImmobilieExistsAsync(dokument.ImmobilieId, cancellationToken).ConfigureAwait(false);

        if (dokument.HinzugefuegtAm == default)
        {
            dokument.HinzugefuegtAm = DateTime.Now;
        }

        var id = await _dokumentRepository.AddAsync(dokument, cancellationToken).ConfigureAwait(false);
        dokument.Id = id;
        return dokument;
    }

    public async Task UpdateAsync(ImmobilieDokument dokument, CancellationToken cancellationToken = default)
    {
        if (dokument.Id <= 0)
        {
            throw new ValidationException("Ungültige Dokument-ID für die Aktualisierung.");
        }

        Normalize(dokument);
        EnsureValid(dokument);
        await EnsureImmobilieExistsAsync(dokument.ImmobilieId, cancellationToken).ConfigureAwait(false);

        await _dokumentRepository.UpdateAsync(dokument, cancellationToken).ConfigureAwait(false);
    }

    public Task DeleteAsync(int id, CancellationToken cancellationToken = default) =>
        _dokumentRepository.DeleteAsync(id, cancellationToken);

    private async Task EnsureImmobilieExistsAsync(int immobilieId, CancellationToken cancellationToken)
    {
        var immobilie = await _immobilieRepository.GetByIdAsync(immobilieId, cancellationToken).ConfigureAwait(false);
        if (immobilie is null)
        {
            throw new ValidationException($"Die referenzierte Immobilie (ID {immobilieId}) existiert nicht.");
        }
    }

    private void EnsureValid(ImmobilieDokument dokument)
    {
        var result = _validator.Validate(dokument);
        if (!result.IsValid)
        {
            throw new ValidationException(result.Errors);
        }
    }

    private static void Normalize(ImmobilieDokument dokument)
    {
        dokument.Bezeichnung = dokument.Bezeichnung.Trim();
        dokument.Dateiname = Path.GetFileName(dokument.Dateiname.Trim());
        dokument.Dateiendung = Path.GetExtension(dokument.Dateiname).ToLowerInvariant();
        dokument.BetragOhneMwst = dokument.BetragOhneMwst.HasValue
            ? Math.Round(dokument.BetragOhneMwst.Value, 2, MidpointRounding.AwayFromZero)
            : null;
        dokument.BetragInklMwst = Math.Round(dokument.BetragInklMwst, 2, MidpointRounding.AwayFromZero);
        if (dokument.Dateiinhalt.Length > 0)
        {
            dokument.Dateigroesse = dokument.Dateiinhalt.LongLength;
        }
    }
}
