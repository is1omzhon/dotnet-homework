using generics.Models;

Console.WriteLine("TASK 1");
ValueHolder<int> num = new ValueHolder<int>(25);
num.Show();

Console.WriteLine("------------------------------");
Console.WriteLine("TASK 2");

NamedValue<int, string> values = new NamedValue<int, string>(101, "Laptop");
values.Describe();

var values2 = new NamedValue<string, double>("Curruncy", 12450.50);
values2.Describe();


Console.WriteLine("------------------------------");
Console.WriteLine("TASK 3");
GenericQueue<string> queue = new GenericQueue<string>();

queue.Enqueue("Ali");
queue.Enqueue("Vali");
queue.Enqueue("Hasan");

Console.WriteLine(queue.Count); 

Console.WriteLine(queue.Peek()); 
Console.WriteLine(queue.Count); 

Console.WriteLine(queue.Dequeue()); 
Console.WriteLine(queue.Count); 

Console.WriteLine(queue.Peek());