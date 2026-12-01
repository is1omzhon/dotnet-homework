namespace generics.Models;

public class GenericQueue<T>
{
    private List<T> _items = new List<T>();

    public int Count => _items.Count;

    public void Enqueue(T item)
    {
        _items.Add(item);
    }

    public T Dequeue()
    {
        if (_items.Count == 0)
        {
            throw new InvalidOperationException("items bush bula olmaydi!");
        }

        T firstItem = _items[0];
        _items.RemoveAt(0);
        return firstItem;
    }

    public T Peek()
    {
        if (_items.Count == 0)
        {
            throw new InvalidOperationException("Queue bush!");
        }

        T firstItem = _items[0];
        return firstItem;
    }
}