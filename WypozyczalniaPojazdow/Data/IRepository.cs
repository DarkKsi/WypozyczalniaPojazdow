using WypozyczalniaPojazdow.Models;

namespace WypozyczalniaPojazdow.Data;

public interface IRepository<T> where T : class, IEntity
{
    IReadOnlyList<T> GetAll();
    T? GetById(int id);
    void Add(T item);
    void Update(T item);
    void Delete(int id);
}
