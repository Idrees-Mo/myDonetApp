namespace TaskManager;

// Task is the core domain model.
// Comparable to a TypeScript interface + behavior methods in one class.
// Angular/Express mapping:
// - Similar to a shared interface/type plus helper methods.
// - In backend terms, this is your domain entity.
public class Task
{
    // Unique identifier managed by TaskService.
    public int Id { get; set; }

    // Non-nullable string properties initialize to empty string to satisfy nullable checks.
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    // Completion state fields.
    public bool IsCompleted { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }

    // Enum for priority classification.
    public Priority TaskPriority { get; set; }

    // Nullable means task may exist without category.
    public Category? Category { get; set; }

    // Constructor sets sensible defaults for new tasks.
    // Equivalent to setting defaults in a DTO/entity factory.
    public Task()
    {
        // Timestamp at creation time.
        CreatedAt = DateTime.Now;

        // Default priority if caller does not provide one.
        TaskPriority = Priority.Medium;
    }

    // Domain behavior: mark task as completed and stamp completion time.
    public void MarkComplete()
    {
        IsCompleted = true;
        CompletedAt = DateTime.Now;
    }

    // Controls how a task is displayed when printed in Console.WriteLine(task).
    public override string ToString()
    {
        // Visual status indicator.
        string status = IsCompleted ? "[✓]" : "[ ]";

        // Include category label only when category exists.
        string catLabel = Category != null ? $" [{Category.Name}]" : "";

        // Final output shown in list/search screens.
        return $"{status} ID:{Id} - {Title}{catLabel}";
    }
}