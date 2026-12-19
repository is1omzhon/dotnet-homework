using files.Models;
using System.Collections;
using System.Runtime.InteropServices;
using System.Text.Json;

Console.WriteLine("TASK 1");

string folder = "data";
string fileName = Path.Combine(folder, "tasks.json");

Console.WriteLine($"Relative: {fileName}");
Console.WriteLine($"Current directory: {Environment.CurrentDirectory}");
Console.WriteLine($"Absolute: {Path.GetFullPath(fileName)}");
Console.WriteLine($"Fayl nomi: {Path.GetFileName(fileName)}");
Console.WriteLine($"Kengaytma: {Path.GetExtension(fileName)}");

Console.WriteLine("-------------------------------------");
Console.WriteLine("TASK 2");

Directory.CreateDirectory("data");

string filePath = Path.Combine("data", "notes.txt");

File.WriteAllText(filePath, "Matnning birinchi qatori");
File.AppendAllText(filePath, Environment.NewLine + "Ikkinchi qator!");

string allText = File.ReadAllText(filePath);
Console.WriteLine(allText);


Console.WriteLine("-------------------------------------");
Console.WriteLine("TASK 3");

if (Directory.Exists("data"))
{
    string[] files = Directory.GetFiles("data");

    foreach (string file in files)
    {
        string fileName = Path.GetFileName(file);
        Console.WriteLine(fileName);
    }
}
else
{
    Console.WriteLine("data papkasi yo'q");
}


Console.WriteLine("-------------------------------------");
Console.WriteLine("TASK 4");

var student = new Student
{
    Id = 1,
    Name = "Ali",
    Age = 20
};

var options = new JsonSerializerOptions
{
    WriteIndented = true
};

string json = JsonSerializer.Serialize(student ,options);

string folder = "data";
Directory.CreateDirectory(folder);
string filePath = Path.Combine(folder, "student.json");
File.WriteAllText(filePath, json);

Console.WriteLine("JSON faylga saqlandi:");
Console.WriteLine(json);

string savedJson = File.ReadAllText(filePath);
Student? loadedStudent = JsonSerializer.Deserialize<Student>(savedJson);

if (loadedStudent is not null)
{
    Console.WriteLine("\nTiklangan student:");
    Console.WriteLine($"Id: {loadedStudent.Id}");
    Console.WriteLine($"Name: {loadedStudent.Name}");
    Console.WriteLine($"Age: {loadedStudent.Age}");
}
else
{
    Console.WriteLine("\nXato: JSON ichida student topilmadi.");
}


Console.WriteLine("-------------------------------------");
Console.WriteLine("TASK 5");

List<Student> students = new()
{
    new Student {Id = 1, Name = "Ali", Age = 20},
    new Student {Id = 2, Name = "Lola", Age = 25},
    new Student {Id = 3, Name = "Vali", Age = 18}
};

var options = new JsonSerializerOptions {WriteIndented = true};
string json = JsonSerializer.Serialize(students, options);

Directory.CreateDirectory("data");
string filePath = Path.Combine("data", "students.json");
File.WriteAllText(filePath, json);

Console.WriteLine("JSON faylga saqlandi:");
Console.WriteLine(json);

string savedJson = File.ReadAllText(filePath);
List<Student>? loadedStudents = JsonSerializer.Deserialize<List<Student>>(savedJson);

if (loadedStudents is not null)
{
    foreach (var student in loadedStudents)
    {
        Console.WriteLine($"Id: {student.Id}, Name: {student.Name}, Age: {student.Age}");
    }
}
else
{
    Console.WriteLine("JSON ichida studentlar topilmadi.");
}

Console.WriteLine("-------------------------------------");
Console.WriteLine("TASK 6");


string folder = "data";
string filePath = Path.Combine(folder, "students.json");

Console.WriteLine("\n1. Fayl yo'q!");

try
{
    string savedJson = File.ReadAllText(filePath);
    List<Student>? loaded = JsonSerializer.Deserialize<List<Student>>(savedJson);
    Console.WriteLine("Fayl o'qildi.");
}
catch (FileNotFoundException)
{
    Console.WriteLine("Fayl topilmadi.");
}
catch (JsonException ex)
{
    Console.WriteLine($"JSON formatida xato: {ex.Message}");
}
catch (IOException ex)
{
    Console.WriteLine($"Faylni o'qishda xato: {ex.Message}");
}


Console.WriteLine("\n2. JSON buzilgan");

Directory.CreateDirectory(folder);
string brokenJson = "{ \"Id\": 1, }";   
File.WriteAllText(filePath, brokenJson);

try
{
    string savedJson = File.ReadAllText(filePath);
    List<Student>? loaded = JsonSerializer.Deserialize<List<Student>>(savedJson);
    Console.WriteLine("JSON o'qildi.");
}
catch (FileNotFoundException)
{
    Console.WriteLine("Fayl topilmadi.");
}
catch (JsonException ex)
{
    Console.WriteLine($"JSON formatida xato: {ex.Message}");
}
catch (IOException ex)
{
    Console.WriteLine($"Faylni o'qishda xato: {ex.Message}");
}

Console.WriteLine("\n 3. Fayl o'zgarganmi? ");

string afterJson = File.ReadAllText(filePath);
Console.WriteLine($"Fayl o'zgardimi? {afterJson != brokenJson}");



var service = new TaskService();
var tasks = service.Load();

while (true)
{
    Console.WriteLine("\n1. Qo'shish  2. Ko'rish  3. Belgilash  0. Chiqish");
    Console.Write("Tanlang: ");

    string? choice = Console.ReadLine();

    if (choice == "0") return;

    if (choice == "1")
    {
        Console.Write("Nomi: ");
        string? title = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(title))
        {
            tasks.Add(new TaskItem { Title = title.Trim() });
            service.Save(tasks);
            Console.WriteLine("Qo'shildi");
        }
    }
    else if (choice == "2")
    {
        for (int i = 0; i < tasks.Count; i++)
        {
            string mark = tasks[i].IsCompleted ? "✅" : "⬜";
            Console.WriteLine($"{i + 1}. {mark} {tasks[i].Title}");
        }
    }
    else if (choice == "3")
    {
        Console.Write("Raqam: ");
        if (int.TryParse(Console.ReadLine(), out int n) && n >= 1 && n <= tasks.Count)
        {
            tasks[n - 1].IsCompleted = true;
            service.Save(tasks);
            Console.WriteLine("Belgilandi");
        }
        else
        {
            Console.WriteLine("Topilmadi");
        }
    }
    else
    {
        Console.WriteLine("Noto'g'ri tanlov");
    }
}