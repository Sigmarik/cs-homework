using TaskManager.Models;
using TaskManager.Services;
using TaskStatus = TaskManager.Models.TaskStatus;

namespace TaskManager.UI;

public static class ConsoleInterface
{
    private static readonly TaskService CurrentTaskService = new();
    private const string DataFilePath = "tasks.json";

    public static async Task StartAsync()
    {
        CurrentTaskService.OnTaskOverdue += PrintOverdueNotification;

        await CurrentTaskService.LoadTasksAsync(DataFilePath);

        var isRunning = true;
        while (isRunning)
        {
            Console.WriteLine("1. Create Task");
            Console.WriteLine("2. View Tasks");
            Console.WriteLine("3. Edit Task");
            Console.WriteLine("4. Delete Task");
            Console.WriteLine("5. Search Tasks");
            Console.WriteLine("6. Statistics");
            Console.WriteLine("7. Save Tasks");
            Console.WriteLine("0. Exit");
            Console.Write("Select option: ");

            var userInput = Console.ReadLine();

            try
            {
                switch (userInput)
                {
                    case "1":
                        CreateTask();
                        break;
                    case "2":
                        ViewTasks();
                        break;
                    case "3":
                        EditTask();
                        break;
                    case "4":
                        DeleteTask();
                        break;
                    case "5":
                        SearchTasks();
                        break;
                    case "6":
                        ShowStatistics();
                        break;
                    case "7":
                        await SaveTasksAsync();
                        break;
                    case "0":
                        await SaveTasksAsync();
                        isRunning = false;
                        break;
                    default:
                        Console.WriteLine("Invalid option");
                        break;
                }
            }
            catch (Exception exception)
            {
                Console.WriteLine(exception.Message);
            }
        }

        CurrentTaskService.Dispose();
    }

    private static void PrintOverdueNotification(TaskItem overdueTask)
    {
        Console.WriteLine($"\n[NOTIFICATION] Task is overdue: {overdueTask.Title}\n");
    }

    private static void CreateTask()
    {
        Console.Write("Title: ");
        var taskTitle = Console.ReadLine() ?? string.Empty;

        Console.Write("Description: ");
        var taskDescription = Console.ReadLine() ?? string.Empty;

        Console.Write("Priority (Low, Medium, High): ");
        var priorityInput = Console.ReadLine() ?? string.Empty;
        var taskPriority = Enum.Parse<TaskPriority>(priorityInput, true);

        Console.Write("Deadline (yyyy-MM-dd HH:mm): ");
        var deadlineInput = Console.ReadLine() ?? string.Empty;
        var taskDeadline = DateTime.Parse(deadlineInput);

        Console.Write("Status (New, InProgress, Done): ");
        var statusInput = Console.ReadLine() ?? string.Empty;
        var taskStatus = Enum.Parse<TaskStatus>(statusInput, true);

        var newTask = new TaskItem
        {
            Title = taskTitle,
            Description = taskDescription,
            Priority = taskPriority,
            Deadline = taskDeadline,
            Status = taskStatus
        };

        CurrentTaskService.AddTask(newTask);
        Console.WriteLine("Task created");
    }

    private static void ViewTasks()
    {
        Console.WriteLine("1. All");
        Console.WriteLine("2. Done");
        Console.WriteLine("3. Not Done");
        Console.WriteLine("4. High Priority");
        Console.Write("Select filter: ");

        var filterInput = Console.ReadLine();
        var displayedTasks = filterInput switch
        {
            "1" => CurrentTaskService.GetAllTasks(),
            "2" => CurrentTaskService.GetDoneTasks(),
            "3" => CurrentTaskService.GetNotDoneTasks(),
            "4" => CurrentTaskService.GetHighPriorityTasks(),
            _ => throw new Exception("Invalid filter")
        };

        foreach (var task in displayedTasks)
        {
            Console.WriteLine($"{task.Id} - {task.Title} [{task.Priority}] [{task.Status}] (Deadline: {task.Deadline})");
        }
    }

    private static void EditTask()
    {
        Console.Write("Task Id: ");
        var taskIdInput = Console.ReadLine() ?? string.Empty;
        var taskId = Guid.Parse(taskIdInput);

        Console.Write("New Title: ");
        var newTitle = Console.ReadLine() ?? string.Empty;

        Console.Write("New Description: ");
        var newDescription = Console.ReadLine() ?? string.Empty;

        Console.Write("New Priority (Low, Medium, High): ");
        var priorityInput = Console.ReadLine() ?? string.Empty;
        var newPriority = Enum.Parse<TaskPriority>(priorityInput, true);

        Console.Write("New Status (New, InProgress, Done): ");
        var statusInput = Console.ReadLine() ?? string.Empty;
        var newStatus = Enum.Parse<TaskStatus>(statusInput, true);

        CurrentTaskService.EditTask(taskId, newTitle, newDescription, newPriority, newStatus);
        Console.WriteLine("Task updated");
    }

    private static void DeleteTask()
    {
        Console.Write("Task Id: ");
        var taskIdInput = Console.ReadLine() ?? string.Empty;
        var taskId = Guid.Parse(taskIdInput);

        CurrentTaskService.RemoveTask(taskId);
        Console.WriteLine("Task deleted");
    }

    private static void SearchTasks()
    {
        Console.Write("Search term: ");
        var searchTerm = Console.ReadLine() ?? string.Empty;
        var searchResults = CurrentTaskService.SearchTasks(searchTerm);

        foreach (var foundTask in searchResults)
        {
            Console.WriteLine($"{foundTask.Id} - {foundTask.Title}");
        }
    }

    private static void ShowStatistics()
    {
        Console.WriteLine($"Total: {CurrentTaskService.GetTotalTaskCount()}");
        Console.WriteLine($"Done: {CurrentTaskService.GetDoneTaskCount()}");
        Console.WriteLine($"Overdue: {CurrentTaskService.GetOverdueTaskCount()}");

        var priorityStats = CurrentTaskService.GetPriorityStatistics();
        foreach (var priorityStatPair in priorityStats)
        {
            Console.WriteLine($"{priorityStatPair.Key}: {priorityStatPair.Value}");
        }
    }

    private static async Task SaveTasksAsync()
    {
        await CurrentTaskService.SaveTasksAsync(DataFilePath);
        Console.WriteLine("Tasks saved");
    }
}

