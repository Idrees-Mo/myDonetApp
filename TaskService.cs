// TaskService.cs
using System.Collections.Generic;
using System.Linq;

namespace TaskManager;

public class TaskService
{
    private List<Task> _tasks = new List<Task>();
    private int _nextId = 1;

    // CRUD Operations
    
    public Task CreateTask(string title, string description, Priority priority = Priority.Medium)
    {
        var task = new Task
        {
            Id = _nextId++,
            Title = title,
            Description = description,
            TaskPriority = priority
        };
        
        _tasks.Add(task);
        return task;
    }

    public bool UpdateTask(int id, string? title = null, string? description = null, Priority? priority = null)
    {
        var task = GetTaskById(id);
        if (task == null) return false;
        
        if (!string.IsNullOrEmpty(title)) task.Title = title;
        if (!string.IsNullOrEmpty(description)) task.Description = description;
        if (priority.HasValue) task.TaskPriority = priority.Value;
        
        return true;
    }

    public List<Task> GetTasksCreatedToday()
    {
        return _tasks.Where(t => t.CreatedAt.Date == DateTime.Today).ToList();
    }

    public bool ClearCompletedTasks()
    {
        int beforeCount = _tasks.Count;
        _tasks = _tasks.Where(t => !t.IsCompleted).ToList();
        return _tasks.Count < beforeCount; // Return true if any tasks were removed
    }
    
    public List<Task> GetAllTasks()
    {
        return _tasks;
    }
    
    public List<Task> GetPendingTasks()
    {
        return _tasks.Where(t => !t.IsCompleted).ToList();
    }
    
    public Task? GetTaskById(int id)
    {
        return _tasks.FirstOrDefault(t => t.Id == id);
    }
    
    public bool CompleteTask(int id)
    {
        var task = GetTaskById(id);
        if (task == null) return false;
        
        task.MarkComplete();
        return true;
    }
    
    public bool DeleteTask(int id)
    {
        var task = GetTaskById(id);
        if (task == null) return false;
        
        return _tasks.Remove(task);
    }
    
    // LINQ queries - similar to array methods in JS!
    public List<Task> GetTasksByPriority(Priority priority)
    {
        return _tasks.Where(t => t.TaskPriority == priority).ToList();
    }
    
    public int GetCompletedCount()
    {
        return _tasks.Count(t => t.IsCompleted);
    }
}