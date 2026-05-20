using TaskManager.Models;
using TaskManager.Delegates;
using TaskStatus = TaskManager.Models.TaskStatus;

namespace TaskManager.Services;

public class TaskService : IDisposable
{
    private List<TaskItem> _tasks = new();
    private readonly CancellationTokenSource _cancellationTokenSource = new();
    private readonly Task _backgroundCheckerTask;
    public event OverdueTaskNotification? OnTaskOverdue;

    public TaskService()
    {
        _backgroundCheckerTask = Task.Run(CheckDeadlinesAsync);
    }

    public void AddTask(TaskItem newTask)
    {
        _tasks.Add(newTask);
    }

    public void RemoveTask(Guid taskId)
    {
        var taskToRemove = _tasks.FirstOrDefault(task => task.Id == taskId);
        if (taskToRemove != null)
        {
            _tasks.Remove(taskToRemove);
        }
    }

    public void EditTask(Guid taskId, string newTitle, string newDescription, TaskPriority newPriority, TaskStatus newStatus)
    {
        var taskToEdit = _tasks.FirstOrDefault(task => task.Id == taskId);
        if (taskToEdit == null)
        {
            throw new ArgumentException("Task not found");
        }

        taskToEdit.Title = newTitle;
        taskToEdit.Description = newDescription;
        taskToEdit.Priority = newPriority;
        taskToEdit.Status = newStatus;
    }

    public IEnumerable<TaskItem> GetAllTasks() => _tasks.ToList();
    public IEnumerable<TaskItem> GetDoneTasks() => _tasks.Where(task => task.Status == TaskStatus.Done).ToList();
    public IEnumerable<TaskItem> GetNotDoneTasks() => _tasks.Where(task => task.Status != TaskStatus.Done).ToList();
    public IEnumerable<TaskItem> GetHighPriorityTasks() => _tasks.Where(task => task.Priority == TaskPriority.High).ToList();

    public IEnumerable<TaskItem> SearchTasks(string searchTerm)
    {
        return _tasks.Where(task => 
            task.Title.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) || 
            task.Status.ToString().Contains(searchTerm, StringComparison.OrdinalIgnoreCase) || 
            task.Priority.ToString().Contains(searchTerm, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    public int GetTotalTaskCount() => _tasks.Count;
    public int GetDoneTaskCount() => _tasks.Count(task => task.Status == TaskStatus.Done);
    public int GetOverdueTaskCount() => _tasks.Count(task => task.Deadline < DateTime.Now && task.Status != TaskStatus.Done);

    public Dictionary<TaskPriority, int> GetPriorityStatistics()
    {
        var priorityStats = new Dictionary<TaskPriority, int>();
        foreach (TaskPriority priorityLevel in Enum.GetValues(typeof(TaskPriority)))
        {
            priorityStats[priorityLevel] = _tasks.Count(task => task.Priority == priorityLevel);
        }
        return priorityStats;
    }

    public async Task SaveTasksAsync(string filePath)
    {
        await StorageService.SaveToFileAsync(filePath, _tasks);
    }

    public async Task LoadTasksAsync(string filePath)
    {
        _tasks = await StorageService.LoadFromFileAsync<TaskItem>(filePath);
    }

    private async Task CheckDeadlinesAsync()
    {
        var notifiedTasks = new HashSet<Guid>();
        while (!_cancellationTokenSource.Token.IsCancellationRequested)
        {
            try
            {
                await Task.Delay(5000, _cancellationTokenSource.Token);
                var overdueTasks = _tasks.Where(task => task.Deadline < DateTime.Now && task.Status != TaskStatus.Done).ToList();
                foreach (var overdueTask in overdueTasks)
                {
                    if (!notifiedTasks.Contains(overdueTask.Id))
                    {
                        OnTaskOverdue?.Invoke(overdueTask);
                        notifiedTasks.Add(overdueTask.Id);
                    }
                }
            }
            catch (TaskCanceledException)
            {
                break;
            }
        }
    }

    public void Dispose()
    {
        _cancellationTokenSource.Cancel();
        _backgroundCheckerTask.Wait();
        _cancellationTokenSource.Dispose();
    }
}

