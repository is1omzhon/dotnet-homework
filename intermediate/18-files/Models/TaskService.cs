using System.IO;
using System.Text.Json;
using files.Models;

public class TaskService
{
    private readonly string _filePath = "data/tasks.json";
    private readonly JsonSerializerOptions _options = new() { WriteIndented = true };

    public List<TaskItem> Load()
    {
        if (!File.Exists(_filePath))
            return new List<TaskItem>();

        try
        {
            string json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<TaskItem>>(json) ?? new List<TaskItem>();
        }
        catch (JsonException ex)
        {
            Console.WriteLine($"JSON xato: {ex.Message}");
            return new List<TaskItem>();
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Fayl xato: {ex.Message}");
            return new List<TaskItem>();
        }
    }

    public void Save(List<TaskItem> tasks)
    {
        try
        {
            Directory.CreateDirectory("data");
            string json = JsonSerializer.Serialize(tasks, _options);
            File.WriteAllText(_filePath, json);
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Saqlash xato: {ex.Message}");
        }
    }
}