using System.Collections;
using nullability.Models;

Console.WriteLine("TASK 1!");

string? nickname = null; 
if(nickname == null)
{
    Console.WriteLine("Mehmon");
}

Console.WriteLine("-------------------------------------");
Console.WriteLine("TASK 2!");

Student? student = null;
Console.WriteLine(student?.Name ?? "Talaba topilmadi");

var student1 = new Student();
student1.Name = "Ali";
Console.WriteLine($"Name: {student1.Name}"); 
