// TaskService.cs
using System.Collections.Generic;
using System.Linq;

namespace TaskManager;

public class TaskService
{
    private List<Task> _tasks = new List<Task>();
    // For category management
    private List<Category> _categories = new List<Category>();
    private int _nextId = 1;
    private int _nextCatId = 1;

    // For persistence, we use a simple file storage mechanism
     private readonly FileStorage _storage = new FileStorage();

    // CRUD Operations

    // Add this method to save automatically
    private void Save()
    {
        _storage.SaveTasks(_tasks);
    }

    // Search and filter methods
    public List<Task> SearchTasks(string searchTerm)
{
    if (string.IsNullOrWhiteSpace(searchTerm))
    {
        return _tasks; // Return everything if search is empty
    }

    // Convert to lower case for a case-insensitive search
    string lowerTerm = searchTerm.ToLower();

    return _tasks.Where(t => 
        t.Title.ToLower().Contains(lowerTerm) || 
        t.Description.ToLower().Contains(lowerTerm)
    ).ToList();
}

    // Category Management
    public Category AddCategory(string name)
    {
        var category = new Category { Id = _nextCatId++, Name = name };
        _categories.Add(category);
        return category;
    }

    public List<Category> GetCategories() => _categories;

    // New LINQ query for categories
    public List<Task> GetTasksByCategory(string categoryName)
    {
        return _tasks.Where(t => t.Category?.Name == categoryName).ToList();
    }
    
    public Task CreateTask(string title, string description, Priority priority = Priority.Medium, Category? category = null)
    {
        var task = new Task
        {
            Id = _nextId++,
            Title = title,
            Description = description,
            TaskPriority = priority,
            Category = category
        };
        
        _tasks.Add(task);
        // _storage.SaveTasks(_tasks);
        Save();
        return task;
    }

    public bool UpdateTask(int id, string? title = null, string? description = null, Priority? priority = null, Category? category = null)
    {
        var task = GetTaskById(id);
        if (task == null) return false;
        
        if (!string.IsNullOrEmpty(title)) task.Title = title;
        if (!string.IsNullOrEmpty(description)) task.Description = description;
        if (priority.HasValue) task.TaskPriority = priority.Value;
        if (category != null) task.Category = category;
        
        // _storage.SaveTasks(_tasks)
        Save();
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
        Save();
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
        // _storage.SaveTasks(_tasks);
        Save();
        return true;
    }
    
    public bool DeleteTask(int id)
    {
        var task = GetTaskById(id);
        if (task == null) return false;
        
        bool removed = _tasks.Remove(task);
        if (removed) Save();
        return removed;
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