
Console.WriteLine("TASK 1");
string relativePath = Path.Combine("data", "tasks.json");

Console.WriteLine(Environment.CurrentDirectory);
Console.WriteLine(Path.GetFullPath(relativePath));
Console.WriteLine(Path.GetFileName(relativePath));
Console.WriteLine(Path.GetExtension(relativePath));


Console.WriteLine("-------------------------------------");
Console.WriteLine("TASK 2 — Matnli fayl");

Directory.CreateDirectory("data");

string filePath = Path.Combine("data", "notes.txt");
File.WriteAllText(filePath, "Birinchi qator");
File.AppendAllText(filePath, Environment.NewLine + "Ikkinchi qator");

string text = File.ReadAllText(filePath);
Console.WriteLine(text);


Console.WriteLine("-------------------------------------");
Console.WriteLine("TASK 3 ");

string folder = "data";

if (!Directory.Exists(folder))
{
    Console.WriteLine($"'{folder}' papkasi topilmadi.");
    return;
}

string[] files = Directory.GetFiles(folder);

Console.WriteLine($"'{folder}' papkasidagi fayllar:");

foreach (string file in files)
{
    string fileName = Path.GetFileName(file);
    Console.WriteLine($"- {fileName}");
}