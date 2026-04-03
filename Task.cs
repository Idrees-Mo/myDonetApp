// Task.cs
namespace TaskManager;

public class Task
{
    // Properties (like TypeScript interfaces but with more features)
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;  // Initialize to avoid null
    public string Description { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }  // Nullable type

    // Add this line:
    public Priority TaskPriority { get; set; }

    // Add this property
    public Category? Category { get; set; }
    
    // Constructor
    public Task()
    {
        CreatedAt = DateTime.Now;
        TaskPriority = Priority.Medium; // Default value
    }
    
    // Method
    public void MarkComplete()
    {
        IsCompleted = true;
        CompletedAt = DateTime.Now;
    }
    
    // Override ToString() - like toString() in JS
    public override string ToString()
    {
        string status = IsCompleted ? "[✓]" : "[ ]";
        // Add category label if exists
        string catLabel = Category != null ? $" [{Category.Name}]" : "";
        return $"{status} ID:{Id} - {Title}{catLabel}";
    }
}