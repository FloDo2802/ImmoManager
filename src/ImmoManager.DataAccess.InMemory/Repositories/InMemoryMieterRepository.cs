using ImmoManager.DataAccess.Abstractions;
using ImmoManager.Domain.Entities;

namespace ImmoManager.DataAccess.InMemory.Repositories;

public sealed class InMemoryMieterRepository : IMieterRepository
{
    private readonly InMemoryDataStore _store;

    public InMemoryMieterRepository(InMemoryDataStore store)
    {
        _store = store;
    }

    public Task<IReadOnlyList<Mieter>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        lock (_store.SyncRoot)
        {
            IReadOnlyList<Mieter> list = _store.Mieter
                .OrderBy(m => m.Nachname, StringComparer.OrdinalIgnoreCase)
                .ThenBy(m => m.Vorname, StringComparer.OrdinalIgnoreCase)
                .ThenBy(m => m.Id)
                .Select(InMemoryDataStore.Clone)
                .ToList();
            return Task.FromResult(list);
        }
    }

    public Task<Mieter?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        lock (_store.SyncRoot)
        {
            var found = _store.Mieter.FirstOrDefault(m => m.Id == id);
            return Task.FromResult(found is not null ? InMemoryDataStore.Clone(found) : null);
        }
    }

    public Task<int> AddAsync(Mieter mieter, CancellationToken cancellationToken = default)
    {
        lock (_store.SyncRoot)
        {
            var entity = InMemoryDataStore.Clone(mieter);
            entity.Id = _store.NextMieterId();
            _store.Mieter.Add(entity);
            mieter.Id = entity.Id;
            return Task.FromResult(entity.Id);
        }
    }

    public Task UpdateAsync(Mieter mieter, CancellationToken cancellationToken = default)
    {
        lock (_store.SyncRoot)
        {
            var existing = _store.Mieter.FirstOrDefault(m => m.Id == mieter.Id);
            if (existing is not null)
            {
                existing.Vorname = mieter.Vorname;
                existing.Nachname = mieter.Nachname;
                existing.Alter = mieter.Alter;
                existing.Telefonnummer = mieter.Telefonnummer;
                existing.Grundmiete = mieter.Grundmiete;
                existing.Nebenkosten = mieter.Nebenkosten;
                existing.BezahlteKaution = mieter.BezahlteKaution;
                existing.Einzugsdatum = mieter.Einzugsdatum;
                existing.Auszugsdatum = mieter.Auszugsdatum;
            }

            return Task.CompletedTask;
        }
    }

    public Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        lock (_store.SyncRoot)
        {
            _store.Mieter.RemoveAll(m => m.Id == id);
            // Entspricht ON DELETE CASCADE auf wohnung_mieter in SQLite
            foreach (var wohnung in _store.Wohnungen)
            {
                wohnung.MieterIds.RemoveAll(mid => mid == id);
                wohnung.Mieter.RemoveAll(m => m.Id == id);
            }

            return Task.CompletedTask;
        }
    }
}
