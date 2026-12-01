using CiteFlux.Core.Models;

namespace CiteFlux.Core.Data;

/// <summary>
/// Contrat générique de persistance des entités métier.
/// Illustre la généricité, l'abstraction et le principe de substitution de Liskov.
/// </summary>
/// <typeparam name="T">Type d'entité dérivant de IIdentifiable</typeparam>
public interface IRepository<T> where T : class, IIdentifiable
{
    void Add(T entity);
    T? GetById(string id);
    IEnumerable<T> GetAll();
    IEnumerable<T> Find(Func<T, bool> predicate);
    bool Update(T entity);
    bool Delete(string id);
    void Clear();
    int Count();
}
