// FileStorage.cs
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace TaskManager;

public class FileStorage
{
    private readonly string _filePath = "tasks.json";
    
    public void SaveTasks(List<Task> tasks)
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(tasks, options);
        File.WriteAllText(_filePath, json);
    }
    
    public List<Task> LoadTasks()
    {
        if (!File.Exists(_filePath))
            return new List<Task>();
        
        string json = File.ReadAllText(_filePath);
        return JsonSerializer.Deserialize<List<Task>>(json) ?? new List<Task>();
    }
}