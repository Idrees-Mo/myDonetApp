using System;
using TaskManager;

namespace TaskManager;

class Program
{
    static void Main(string[] args)
    {
        // Initialize the service
        TaskService taskService = new TaskService();
        bool running = true;

        Console.WriteLine("=== Task Manager App ===");

        while (running)
        {
            Console.WriteLine("\n1. Add Task | 2. List All | 3. Complete Task | 4. Delete | 5. Filter by Category | 6. Search | 7. Exit");
            Console.Write("Choose an option: ");
            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    Console.Write("Enter Title: ");
                    string title = Console.ReadLine() ?? "No Title";
                    Console.Write("Enter Description: ");
                    string desc = Console.ReadLine() ?? "";
                    Console.WriteLine("Select Priority: 1. Low | 2. Medium | 3. High");
                    Console.Write("Choose priority: ");
                    string prioInput = Console.ReadLine() ?? "2";
                    Priority priority = prioInput switch
                    {
                        "1" => Priority.Low,
                        "3" => Priority.High,
                        _ => Priority.Medium
                    };
                    Console.Write("Enter Category (optional): ");
                    string catInput = Console.ReadLine() ?? "";
                    Category? category = null;
                    if (!string.IsNullOrEmpty(catInput))
                    {
                        // Check if category already exists
                        category = taskService.GetCategories().FirstOrDefault(c => c.Name.Equals(catInput, StringComparison.OrdinalIgnoreCase));
                        if (category == null)                        {
                            category = taskService.AddCategory(catInput);
                        }
                    }
                    
                    // Priority defaults to Medium in your Service, but you could ask for it here
                    taskService.CreateTask(title, desc, priority, category);
                    Console.WriteLine("Task added successfully!");
                    break;

                case "2":
                    var tasks = taskService.GetAllTasks();
                    Console.WriteLine("\n--- Your Tasks ---");
                    if (tasks.Count == 0) Console.WriteLine("No tasks found.");
                    foreach (var t in tasks)
                    {
                        // This uses your custom ToString() from Task.cs
                        Console.WriteLine($"{t} ({t.TaskPriority})");
                    }
                    break;

                case "3":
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
                    var filteredTasks = taskService.GetTasksByCategory(categoryName);
                    Console.WriteLine($"\n--- Tasks in Category: {categoryName} ---");
                    if (filteredTasks.Count == 0) Console.WriteLine("No tasks found in this category.");
                    foreach (var t in filteredTasks)                    {
                        Console.WriteLine($"{t} ({t.TaskPriority})");
                    }
                    break;
                
                // Inside your switch(choice) block in Program.cs

                case "6": // Assuming 6 is your new search option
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
                    running = false;
                    break;

                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }
        }
    }
}