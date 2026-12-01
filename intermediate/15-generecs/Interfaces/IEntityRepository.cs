namespace generics.Interfaces;

public interface IEntityRepository<T> where T : IEntity
{
    void Add(T entity);

    T? FindById(int id);

    IReadOnlyList<T> GetAll();

    bool Remove(int id);
}
