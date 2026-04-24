namespace TaskManager;

// Enum is ideal for fixed sets of values.
// Backed by int values by default: Low=0, Medium=1, High=2.
// Similar to a TypeScript union like 'low' | 'medium' | 'high', but strongly typed in C#.
public enum Priority
{
    Low,
    Medium,
    High
}
