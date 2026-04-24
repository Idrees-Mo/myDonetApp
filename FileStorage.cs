using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace TaskManager;

// FileStorage is a tiny persistence adapter.
// It converts the in-memory List<Task> <-> JSON file on disk.
// Angular/Express mapping:
// - Similar to a repository/data-access class.
// - In a real API, this role is usually replaced by a DB client/ORM.
public class FileStorage
{
    // Relative path means file is created in the app's working directory.
    private readonly string _filePath = "tasks.json";

    // Serialize and save all tasks.
    // Comparable to persisting entities via Prisma/TypeORM/EF Core in larger apps.
    public void SaveTasks(List<Task> tasks)
    {
        // WriteIndented = true makes the JSON easier to read while learning.
        var options = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(tasks, options);
        File.WriteAllText(_filePath, json);
    }

    // Read and deserialize tasks from disk.
    public List<Task> LoadTasks()
    {
        // First-run scenario: no file yet, so return empty list.
        if (!File.Exists(_filePath))
            return new List<Task>();

        string json = File.ReadAllText(_filePath);

        // If file is empty/invalid for this model, fallback to empty list.
        return JsonSerializer.Deserialize<List<Task>>(json) ?? new List<Task>();
    }
}