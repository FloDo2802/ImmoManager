using ImmoManager.DataAccess.Abstractions;
using ImmoManager.Domain.Entities;

namespace ImmoManager.DataAccess.InMemory.Repositories;

public sealed class InMemoryWohnungRepository : IWohnungRepository
{
    private readonly InMemoryDataStore _store;

    public InMemoryWohnungRepository(InMemoryDataStore store)
    {
        _store = store;
    }

    public Task<IReadOnlyList<Wohnung>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        lock (_store.SyncRoot)
        {
            IReadOnlyList<Wohnung> list = _store.Wohnungen
                .OrderBy(w => w.ImmobilieId)
                .ThenBy(w => w.Id)
                .Select(_store.CloneWithMieter)
                .ToList();
            return Task.FromResult(list);
        }
    }

    public Task<IReadOnlyList<Wohnung>> GetByImmobilieIdAsync(int immobilieId, CancellationToken cancellationToken = default)
    {
        lock (_store.SyncRoot)
        {
            IReadOnlyList<Wohnung> list = _store.Wohnungen
                .Where(w => w.ImmobilieId == immobilieId)
                .OrderBy(w => w.Id)
                .Select(_store.CloneWithMieter)
                .ToList();
            return Task.FromResult(list);
        }
    }

    public Task<IReadOnlyList<Wohnung>> GetByMieterIdAsync(int mieterId, CancellationToken cancellationToken = default)
    {
        lock (_store.SyncRoot)
        {
            IReadOnlyList<Wohnung> list = _store.Wohnungen
                .Where(w => w.MieterIds.Contains(mieterId))
                .OrderBy(w => w.Id)
                .Select(_store.CloneWithMieter)
                .ToList();
            return Task.FromResult(list);
        }
    }

    public Task<Wohnung?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        lock (_store.SyncRoot)
        {
            var found = _store.Wohnungen.FirstOrDefault(w => w.Id == id);
            return Task.FromResult(found is not null ? _store.CloneWithMieter(found) : null);
        }
    }

    public Task<int> AddAsync(Wohnung wohnung, CancellationToken cancellationToken = default)
    {
        lock (_store.SyncRoot)
        {
            var id = _store.NextWohnungId();
            var stored = new Wohnung
            {
                Id = id,
                ImmobilieId = wohnung.ImmobilieId,
                Bezeichnung = wohnung.Bezeichnung,
                MieterIds = wohnung.MieterIds.Distinct().ToList(),
                Wohnflaeche = wohnung.Wohnflaeche,
                AnzahlRaeume = wohnung.AnzahlRaeume,
                Raeume = wohnung.Raeume.Select(r =>
                {
                    var roomId = _store.NextRaumId();
                    r.Id = roomId;
                    r.WohnungId = id;
                    return new Raum
                    {
                        Id = roomId,
                        WohnungId = id,
                        Bezeichnung = r.Bezeichnung,
                        Quadratmeter = r.Quadratmeter
                    };
                }).ToList()
            };

            _store.Wohnungen.Add(stored);
            wohnung.Id = id;
            return Task.FromResult(id);
        }
    }

    public Task UpdateAsync(Wohnung wohnung, CancellationToken cancellationToken = default)
    {
        lock (_store.SyncRoot)
        {
            var existing = _store.Wohnungen.FirstOrDefault(w => w.Id == wohnung.Id);
            if (existing is not null)
            {
                existing.ImmobilieId = wohnung.ImmobilieId;
                existing.Bezeichnung = wohnung.Bezeichnung;
                existing.MieterIds = wohnung.MieterIds.Distinct().ToList();
                existing.Wohnflaeche = wohnung.Wohnflaeche;
                existing.AnzahlRaeume = wohnung.AnzahlRaeume;
                existing.Raeume = wohnung.Raeume.Select(r =>
                {
                    var roomId = _store.NextRaumId();
                    r.Id = roomId;
                    r.WohnungId = existing.Id;
                    return new Raum
                    {
                        Id = roomId,
                        WohnungId = existing.Id,
                        Bezeichnung = r.Bezeichnung,
                        Quadratmeter = r.Quadratmeter
                    };
                }).ToList();
            }

            return Task.CompletedTask;
        }
    }

    public Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        lock (_store.SyncRoot)
        {
            _store.Wohnungen.RemoveAll(w => w.Id == id);
            return Task.CompletedTask;
        }
    }

    public Task SetMieterAsync(int wohnungId, IReadOnlyCollection<int> mieterIds, CancellationToken cancellationToken = default)
    {
        lock (_store.SyncRoot)
        {
            var existing = _store.Wohnungen.FirstOrDefault(w => w.Id == wohnungId);
            if (existing is not null)
            {
                existing.MieterIds = mieterIds.Distinct().ToList();
            }

            return Task.CompletedTask;
        }
    }
}
