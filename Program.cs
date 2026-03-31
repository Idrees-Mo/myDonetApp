// Program.cs - Our starting point
using System.Security.Cryptography.X509Certificates;

namespace TaskManager;

class Program
{
    static void Main(string[] args)
    {
        // Your code will go here
        // 1. Create a list to hold tasks
        List<Task> myTasks = new List<Task>();

        // 2. Instantiate a new Task
        Task newTask = new Task 
        { 
            Id = 1, 
            Title = "Learn C#", 
            Description = "Master the basics of OOP",
            TaskPriority = Priority.High // Using your Enum here
        };

        Task anotherTask = new Task 
        { 
            Id = 2, 
            Title = "Build a project", 
            Description = "Apply what you've learned in a real project",
            TaskPriority = Priority.Medium
        };

        Task lowPriorityTask = new Task 
        { 
            Id = 3, 
            Title = "Organize workspace", 
            Description = "Clean up and organize your coding environment",
            IsCompleted = true, // Marking this task as completed
            TaskPriority = Priority.Low
        };

        // 3. Add it to the list
        myTasks.Add(newTask);
        myTasks.Add(anotherTask);
        myTasks.Add(lowPriorityTask);

        // 4. Display the tasks
        foreach (var task in myTasks)
        {
            Console.WriteLine(task.ToString());
            Console.WriteLine($"Priority: {task.TaskPriority}");
            Console.WriteLine($"Completed: {task.IsCompleted}");
        }
    }
}