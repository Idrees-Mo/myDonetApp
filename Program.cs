using System;
using TaskManager;

namespace TaskManager;

// Program is the application entry point.
// Think of this file as your "controller" in a very small app:
// it handles user input/output and delegates business logic to TaskService.
// Angular/Express mapping:
// - Similar to a route handler + CLI view combined.
// - Reads input (request-like), calls service, prints output (response-like).
class Program
{
    static void Main(string[] args)
    {
        // TaskService loads existing tasks from tasks.json during construction.
        TaskService taskService = new TaskService();

        // This flag controls the lifetime of the menu loop.
        bool running = true;

        Console.WriteLine("=== Task Manager App ===");

        // Main menu loop: runs until user chooses Exit (option 7).
        while (running)
        {
            Console.WriteLine("\n1. Add Task | 2. List All | 3. Complete Task | 4. Delete | 5. Filter by Category | 6. Search | 7. Exit");
            Console.Write("Choose an option: ");

            // Console.ReadLine() can return null; fallback avoids null reference issues.
            string choice = Console.ReadLine() ?? "";

            // Pattern matching on user choice similar to switch in JS/TS.
            // Angular analogy: this is like branching in a component event handler.
            switch (choice)
            {
                case "1":
                    // Gather input for creating a task.
                    Console.Write("Enter Title: ");
                    string title = Console.ReadLine() ?? "No Title";

                    Console.Write("Enter Description: ");
                    string desc = Console.ReadLine() ?? "";

                    // Convert menu number to enum value.
                    Console.WriteLine("Select Priority: 1. Low | 2. Medium | 3. High");
                    Console.Write("Choose priority: ");
                    string prioInput = Console.ReadLine() ?? "2";

                    // Switch expression maps input text to Priority enum.
                    Priority priority = prioInput switch
                    {
                        "1" => Priority.Low,
                        "3" => Priority.High,
                        _ => Priority.Medium
                    };

                    // Category is optional, so we initialize with null.
                    Console.Write("Enter Category (optional): ");
                    string catInput = Console.ReadLine() ?? "";
                    Category? category = null;

                    // If a category name is provided, reuse existing category object when possible.
                    if (!string.IsNullOrEmpty(catInput))
                    {
                        // Case-insensitive comparison improves UX ("Home" == "home").
                        category = taskService.GetCategories().FirstOrDefault(c => c.Name.Equals(catInput, StringComparison.OrdinalIgnoreCase));

                        // Create category only if it does not already exist.
                        if (category == null)
                        {
                            category = taskService.AddCategory(catInput);
                        }
                    }

                    // Delegate the actual task creation to the service layer.
                    // Express analogy: controller calls service/repository instead of direct DB logic.
                    taskService.CreateTask(title, desc, priority, category);
                    Console.WriteLine("Task added successfully!");
                    break;

                case "2":
                    // Read-only query to get current task list.
                    // Angular analogy: like calling a service method and rendering in template.
                    var tasks = taskService.GetAllTasks();
                    Console.WriteLine("\n--- Your Tasks ---");

                    if (tasks.Count == 0) Console.WriteLine("No tasks found.");

                    foreach (var t in tasks)
                    {
                        // t.ToString() comes from Task.cs override.
                        Console.WriteLine($"{t} ({t.TaskPriority})");
                    }
                    break;

                case "3":
                    // Parse user input safely before passing to service.
                    // Express analogy: validate/parse req.params.id before business logic.
                    Console.Write("Enter Task ID to complete: ");
                    if (int.TryParse(Console.ReadLine(), out int completeId))
                    {
                        bool success = taskService.CompleteTask(completeId);
                        Console.WriteLine(success ? "Task marked done!" : "Task not found.");
                    }
                    break;

                case "4":
                    Console.Write("Enter Task ID to delete: ");
                    if (int.TryParse(Console.ReadLine(), out int deleteId))
                    {
                        bool deleted = taskService.DeleteTask(deleteId);
                        Console.WriteLine(deleted ? "Task removed." : "Task not found.");
                    }
                    break;

                case "5":
                    Console.Write("Enter Category Name to filter: ");
                    string categoryName = Console.ReadLine() ?? "";

                    // Query is case-insensitive in TaskService.
                    var filteredTasks = taskService.GetTasksByCategory(categoryName);
                    Console.WriteLine($"\n--- Tasks in Category: {categoryName} ---");

                    if (filteredTasks.Count == 0) Console.WriteLine("No tasks found in this category.");

                    foreach (var t in filteredTasks)
                    {
                        Console.WriteLine($"{t} ({t.TaskPriority})");
                    }
                    break;

                case "6":
                    // Simple substring search over title + description.
                    // Comparable to a basic in-memory filter before moving to DB queries.
                    Console.Write("Enter search term: ");
                    string term = Console.ReadLine() ?? "";

                    var results = taskService.SearchTasks(term);

                    Console.WriteLine($"\n--- Search Results for '{term}' ---");
                    if (results.Count == 0)
                    {
                        Console.WriteLine("No matching tasks found.");
                    }
                    else
                    {
                        foreach (var t in results)
                        {
                            Console.WriteLine(t.ToString());
                        }
                    }
                    break;

                case "7":
                    // Exit menu loop.
                    running = false;
                    break;

                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }
        }
    }
}