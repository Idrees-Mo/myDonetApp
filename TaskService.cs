using System.Collections.Generic;
using System.Linq;

namespace TaskManager;

// TaskService is the business-logic layer.
// From a frontend perspective, think of this as a local in-memory API service.
// Angular/Express mapping:
// - Angular: similar to an injectable service that holds state + methods.
// - Express: similar to a service layer sitting between controllers and data access.
public class TaskService
{
    // In-memory task collection for the current process.
    private List<Task> _tasks = new List<Task>();

    // Separate category collection to support lookups and reuse.
    private List<Category> _categories = new List<Category>();

    // Auto-increment counters.
    private int _nextId = 1;
    private int _nextCatId = 1;

    // FileStorage handles JSON persistence details.
    private readonly FileStorage _storage = new FileStorage();

    // Constructor bootstraps application state from disk.
    // Angular analogy: like initializing service state in ngOnInit-equivalent setup.
    public TaskService()
    {
        // Load previous state from tasks.json.
        _tasks = _storage.LoadTasks();

        // Ensure new IDs continue after the highest existing ID.
        _nextId = _tasks.Count == 0 ? 1 : _tasks.Max(t => t.Id) + 1;

        // Build category list from loaded tasks:
        // 1) keep only tasks that have a category
        // 2) select the category object
        // 3) group by category name (case-insensitive) to avoid duplicates
        // 4) keep the first item from each group
        _categories = _tasks
            .Where(t => t.Category != null)
            .Select(t => t.Category!)
            .GroupBy(c => c.Name, StringComparer.OrdinalIgnoreCase)
            .Select(g => g.First())
            .ToList();

        // Same ID continuation strategy for categories.
        _nextCatId = _categories.Count == 0 ? 1 : _categories.Max(c => c.Id) + 1;
    }

    // Centralized save method keeps write logic in one place.
    // Same principle as DRY helpers/utilities in Node services.
    private void Save()
    {
        _storage.SaveTasks(_tasks);
    }

    // Search by title/description, case-insensitive.
    // Express analogy: equivalent to a simple contains filter before full-text DB search.
    public List<Task> SearchTasks(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            // Empty search means "show all".
            return _tasks;
        }

        string lowerTerm = searchTerm.ToLower();

        return _tasks.Where(t =>
            t.Title.ToLower().Contains(lowerTerm) ||
            t.Description.ToLower().Contains(lowerTerm)
        ).ToList();
    }

    // Adds a category if it does not already exist; otherwise returns existing one.
    // This is similar to "find-or-create" behavior in backend APIs.
    public Category AddCategory(string name)
    {
        // Normalization prevents creating separate categories from trailing spaces.
        string normalizedName = name.Trim();

        if (string.IsNullOrWhiteSpace(normalizedName))
        {
            throw new ArgumentException("Category name cannot be empty.", nameof(name));
        }

        // Reuse category when same name already exists.
        var existingCategory = _categories.FirstOrDefault(c => c.Name.Equals(normalizedName, StringComparison.OrdinalIgnoreCase));
        if (existingCategory != null)
        {
            return existingCategory;
        }

        // New category path.
        var category = new Category { Id = _nextCatId++, Name = normalizedName };
        _categories.Add(category);
        return category;
    }

    // Returns current category list.
    public List<Category> GetCategories() => _categories;

    // Filter tasks by category name (case-insensitive).
    public List<Task> GetTasksByCategory(string categoryName)
    {
        return _tasks.Where(t => t.Category != null && t.Category.Name.Equals(categoryName, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    // Create operation.
    // Equivalent to POST /tasks handler business logic.
    public Task CreateTask(string title, string description, Priority priority = Priority.Medium, Category? category = null)
    {
        // Initialize new task with generated ID and provided data.
        var task = new Task
        {
            Id = _nextId++,
            Title = title,
            Description = description,
            TaskPriority = priority,
            Category = category
        };

        _tasks.Add(task);
        Save();
        return task;
    }

    // Update operation with optional fields (partial update style).
    // Comparable to PATCH semantics where fields are optional.
    public bool UpdateTask(int id, string? title = null, string? description = null, Priority? priority = null, Category? category = null)
    {
        // Find target task first.
        var task = GetTaskById(id);
        if (task == null) return false;

        // Update only fields that were provided.
        if (!string.IsNullOrEmpty(title)) task.Title = title;
        if (!string.IsNullOrEmpty(description)) task.Description = description;
        if (priority.HasValue) task.TaskPriority = priority.Value;
        if (category != null) task.Category = category;

        Save();
        return true;
    }

    // Query helper for date-based filtering.
    public List<Task> GetTasksCreatedToday()
    {
        return _tasks.Where(t => t.CreatedAt.Date == DateTime.Today).ToList();
    }

    // Removes all completed tasks, returns true if any were removed.
    public bool ClearCompletedTasks()
    {
        int beforeCount = _tasks.Count;
        _tasks = _tasks.Where(t => !t.IsCompleted).ToList();
        Save();
        return _tasks.Count < beforeCount;
    }

    // Returns all tasks (direct list reference).
    public List<Task> GetAllTasks()
    {
        return _tasks;
    }

    // Returns only tasks not yet completed.
    public List<Task> GetPendingTasks()
    {
        return _tasks.Where(t => !t.IsCompleted).ToList();
    }

    // Lookup by primary key style ID.
    // Similar to repository.findById(id).
    public Task? GetTaskById(int id)
    {
        return _tasks.FirstOrDefault(t => t.Id == id);
    }

    // Marks a task complete and persists the update.
    // Equivalent to an update endpoint changing status and saving.
    public bool CompleteTask(int id)
    {
        var task = GetTaskById(id);
        if (task == null) return false;

        task.MarkComplete();
        Save();
        return true;
    }

    // Deletes by ID and persists only when deletion actually happened.
    // Equivalent to DELETE /tasks/:id returning success/failure.
    public bool DeleteTask(int id)
    {
        var task = GetTaskById(id);
        if (task == null) return false;

        bool removed = _tasks.Remove(task);
        if (removed) Save();
        return removed;
    }

    // Query tasks by priority enum.
    public List<Task> GetTasksByPriority(Priority priority)
    {
        return _tasks.Where(t => t.TaskPriority == priority).ToList();
    }

    // Aggregate count of completed tasks.
    public int GetCompletedCount()
    {
        return _tasks.Count(t => t.IsCompleted);
    }
}