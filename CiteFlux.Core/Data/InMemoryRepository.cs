using CiteFlux.Core.Models;

namespace CiteFlux.Core.Data;

/// <summary>
/// Implémentation générique en mémoire vive d'un référentiel de données.
/// Rapide, idéale pour les tests unitaires et le mode volatile.
/// </summary>
public class InMemoryRepository<T> : IRepository<T> where T : class, IIdentifiable
{
    protected readonly Dictionary<string, T> _storage = new(StringComparer.OrdinalIgnoreCase);

    public virtual void Add(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        if (_storage.ContainsKey(entity.Id))
        {
            throw new InvalidOperationException($"Une entité de type {typeof(T).Name} avec l'ID '{entity.Id}' existe déjà.");
        }
        _storage[entity.Id] = entity;
    }

    public virtual T? GetById(string id)
    {
        if (string.IsNullOrWhiteSpace(id)) return null;
        return _storage.TryGetValue(id, out var entity) ? entity : null;
    }

    public virtual IEnumerable<T> GetAll() => _storage.Values.ToList();

    public virtual IEnumerable<T> Find(Func<T, bool> predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);
        return _storage.Values.Where(predicate).ToList();
    }

    public virtual bool Update(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        if (!_storage.ContainsKey(entity.Id)) return false;
        _storage[entity.Id] = entity;
        return true;
    }

    public virtual bool Delete(string id)
    {
        if (string.IsNullOrWhiteSpace(id)) return false;
        return _storage.Remove(id);
    }

    public virtual void Clear() => _storage.Clear();

    public virtual int Count() => _storage.Count;
}
