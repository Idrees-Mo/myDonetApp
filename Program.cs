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
            Console.WriteLine("\n1. Add Task | 2. List All | 3. Complete Task | 4. Delete | 5. Exit");
            Console.Write("Choose an option: ");
            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    Console.Write("Enter Title: ");
                    string title = Console.ReadLine() ?? "No Title";
                    Console.Write("Enter Description: ");
                    string desc = Console.ReadLine() ?? "";
                    
                    // Priority defaults to Medium in your Service, but you could ask for it here
                    taskService.CreateTask(title, desc);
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
                    running = false;
                    break;

                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }
        }
    }
}