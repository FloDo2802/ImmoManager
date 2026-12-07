using ImmoManager.DataAccess.Abstractions;
using ImmoManager.Domain.Entities;

namespace ImmoManager.DataAccess.InMemory.Repositories;

public sealed class InMemoryImmobilieRepository : IImmobilieRepository
{
    private readonly InMemoryDataStore _store;

    public InMemoryImmobilieRepository(InMemoryDataStore store)
    {
        _store = store;
    }

    public Task<IReadOnlyList<Immobilie>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        lock (_store.SyncRoot)
        {
            IReadOnlyList<Immobilie> list = _store.Immobilien
                .OrderBy(i => i.Id)
                .Select(InMemoryDataStore.Clone)
                .ToList();
            return Task.FromResult(list);
        }
    }

    public Task<Immobilie?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        lock (_store.SyncRoot)
        {
            var found = _store.Immobilien.FirstOrDefault(i => i.Id == id);
            return Task.FromResult(found is not null ? InMemoryDataStore.Clone(found) : null);
        }
    }

    public Task<int> AddAsync(Immobilie immobilie, CancellationToken cancellationToken = default)
    {
        lock (_store.SyncRoot)
        {
            var entity = InMemoryDataStore.Clone(immobilie);
            entity.Id = _store.NextImmobilieId();
            _store.Immobilien.Add(entity);
            immobilie.Id = entity.Id;
            return Task.FromResult(entity.Id);
        }
    }

    public Task UpdateAsync(Immobilie immobilie, CancellationToken cancellationToken = default)
    {
        lock (_store.SyncRoot)
        {
            var existing = _store.Immobilien.FirstOrDefault(i => i.Id == immobilie.Id);
            if (existing is not null)
            {
                existing.Bezeichnung = immobilie.Bezeichnung;
                existing.Adresse = immobilie.Adresse;
                existing.Flurnummer = immobilie.Flurnummer;
            }

            return Task.CompletedTask;
        }
    }

    public Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        lock (_store.SyncRoot)
        {
            _store.Immobilien.RemoveAll(i => i.Id == id);
            // Entspricht ON DELETE CASCADE in SQLite
            _store.Wohnungen.RemoveAll(w => w.ImmobilieId == id);
            _store.Dokumente.RemoveAll(d => d.ImmobilieId == id);
            return Task.CompletedTask;
        }
    }
}
