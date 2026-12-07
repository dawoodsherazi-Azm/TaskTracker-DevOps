using TaskTracker.Api.Models;

namespace TaskTracker.Api.Services;

public interface ITaskService
{
    IReadOnlyList<TaskItem> GetAll();
    TaskItem Add(string title);
    TaskItem? Update(int id, string title);
    TaskItem? Toggle(int id);
}

// In-memory store on purpose: keeps the app simple so the focus stays on DevOps.
public class TaskService : ITaskService
{
    private readonly List<TaskItem> _tasks = new();
    private int _nextId = 1;
    private readonly object _lock = new();

    public IReadOnlyList<TaskItem> GetAll()
    {
        lock (_lock) return _tasks.ToList();
    }

    public TaskItem Add(string title)
    {
        lock (_lock)
        {
            var task = new TaskItem { Id = _nextId++, Title = title.Trim() };
            _tasks.Add(task);
            return task;
        }
    }

    public TaskItem? Toggle(int id)
    {
        lock (_lock)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);
            if (task is not null) task.IsDone = !task.IsDone;
            return task;
        }
    }

    public TaskItem? Update(int id, string title)
    {
        lock (_lock)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);
            if (task is not null) task.Title = title.Trim();
            return task;
        }
    }
}
