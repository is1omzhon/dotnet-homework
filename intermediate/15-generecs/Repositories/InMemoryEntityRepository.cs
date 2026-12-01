using generics.Interfaces;
using generics.Models;

namespace generics.Repositories;

public class InMemoryEntityRepository<T> : IEntityRepository<T>
    where T : IEntity
{
    private List<T> _items = new List<T>();

    public void Add(T entity)
    {
        _items.Add(entity);
    }

    public T? FindById(int id)
    {
        foreach (T item in _items)
        {
            if (item.Id == id)
            {
                return item;
            }
        }

        return default;
    }

    public IReadOnlyList<T> GetAll()
    {
        return _items.AsReadOnly();
    }

    public bool Remove(int id)
    {
        T? item = FindById(id);

        if (item == null)
        {
            return false;
        }

        _items.Remove(item);
        return true;
    }
}