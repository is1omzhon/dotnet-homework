namespace generics.Models;

public class ValueHolder<T>
{
    private T _value;
    public T Value 
    {
        get { return _value;}
        set {_value = value;}
    }
    public ValueHolder(T value)
    {
        _value = value;
    }

    public void Show()
    {
        Console.WriteLine($"Qiymat: {Value}");
    }
}