using generics.Interfaces;

namespace generics.Models;

public class Book : IEntity
{
    public int Id { get; }
    public string Title { get; }

    public Book(int id, string title)
    {
        Id = id;
        Title = title;
    }
}