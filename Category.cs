namespace TaskManager;

// Category groups tasks under a user-defined label (e.g., Work, Study, Home).
// Comparable to a small lookup/reference entity in API design.
public class Category
{
    // Numeric ID managed by TaskService.
    public int Id { get; set; }

    // Category display name.
    public string Name { get; set; } = string.Empty;

    // ToString allows direct printing of Category objects in a user-friendly way.
    public override string ToString()
    {
        return Name;
    }
}