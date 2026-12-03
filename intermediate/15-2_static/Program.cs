using System;
using Static.Models;

class Program
{
    static void Main()
    {
        Console.WriteLine("TASK 2");
        var res = TemperatureConverter.CelsiusToFahrenheit(0);
        var res2 = TemperatureConverter.CelsiusToFahrenheit(100);
        var res3 = TemperatureConverter.FahrenheitToCelsius(32);
        var res4 = TemperatureConverter.CelsiusToKelvin(25);

        Console.WriteLine($"Natija 1 : {res}");
        Console.WriteLine($"Natija 2 : {res2}");
        Console.WriteLine($"Natija 3 : {res3}");
        Console.WriteLine($"Natija 4 : {res4}");


        Console.WriteLine("TASK 2");
        Console.WriteLine($"null uchun: {((string?)null).IsBlank()}");  // True
        Console.WriteLine($"\"  \" uchun: {("  ").IsBlank()}");         

        Console.WriteLine($"RemoveSpaces: {"C#  Course".RemoveSpaces()}"); 
        Console.WriteLine($"ToInitials: {"Ali Valiyev".ToInitials()}");     
        Console.WriteLine($"ToInitials: {" Ali   Valiyev ".ToInitials()}"); 
    }
}
