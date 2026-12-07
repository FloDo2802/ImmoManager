using ImmoManager.DataAccess.Abstractions;
using ImmoManager.Domain.Entities;

namespace ImmoManager.DataAccess.InMemory.Repositories;

public sealed class InMemoryImmobilieDokumentRepository : IImmobilieDokumentRepository
{
    private readonly InMemoryDataStore _store;

    public InMemoryImmobilieDokumentRepository(InMemoryDataStore store)
    {
        _store = store;
    }

    public Task<IReadOnlyList<ImmobilieDokument>> GetByImmobilieIdAsync(int immobilieId, CancellationToken cancellationToken = default)
    {
        lock (_store.SyncRoot)
        {
            IReadOnlyList<ImmobilieDokument> list = _store.Dokumente
                .Where(d => d.ImmobilieId == immobilieId)
                .OrderByDescending(d => d.HinzugefuegtAm)
                .ThenByDescending(d => d.Id)
                .Select(d => InMemoryDataStore.Clone(d, includeContent: false))
                .ToList();
            return Task.FromResult(list);
        }
    }

    public Task<ImmobilieDokument?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        lock (_store.SyncRoot)
        {
            var found = _store.Dokumente.FirstOrDefault(d => d.Id == id);
            return Task.FromResult(found is not null ? InMemoryDataStore.Clone(found, includeContent: true) : null);
        }
    }

    public Task<int> AddAsync(ImmobilieDokument dokument, CancellationToken cancellationToken = default)
    {
        lock (_store.SyncRoot)
        {
            var entity = InMemoryDataStore.Clone(dokument, includeContent: true);
            entity.Id = _store.NextDokumentId();
            _store.Dokumente.Add(entity);
            dokument.Id = entity.Id;
            dokument.Dateigroesse = entity.Dateigroesse;
            return Task.FromResult(entity.Id);
        }
    }

    public Task UpdateAsync(ImmobilieDokument dokument, CancellationToken cancellationToken = default)
    {
        lock (_store.SyncRoot)
        {
            var existing = _store.Dokumente.FirstOrDefault(d => d.Id == dokument.Id);
            if (existing is not null)
            {
                existing.Typ = dokument.Typ;
                existing.Bezeichnung = dokument.Bezeichnung;
                existing.BetragOhneMwst = dokument.BetragOhneMwst;
                existing.BetragInklMwst = dokument.BetragInklMwst;

                if (dokument.Dateiinhalt.Length > 0)
                {
                    existing.Dateiname = dokument.Dateiname;
                    existing.Dateiendung = dokument.Dateiendung;
                    existing.Dateiinhalt = dokument.Dateiinhalt.ToArray();
                    existing.Dateigroesse = existing.Dateiinhalt.LongLength;
                }
            }

            return Task.CompletedTask;
        }
    }

    public Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        lock (_store.SyncRoot)
        {
            _store.Dokumente.RemoveAll(d => d.Id == id);
            return Task.CompletedTask;
        }
    }
}
