using Microsoft.EntityFrameworkCore;
using TaskTracker.Api.Data;
using TaskTracker.Api.Models;

namespace TaskTracker.Api.Services;

public interface ITaskService
{
    IReadOnlyList<TaskItem> GetAll();
    TaskItem Add(string title);
    TaskItem? Update(int id, string title);
    TaskItem? Toggle(int id);
}

// Stored in PostgreSQL through EF Core (scoped: one DbContext per request).
public class TaskService(AppDbContext db) : ITaskService
{
    public IReadOnlyList<TaskItem> GetAll() => db.Tasks.AsNoTracking().OrderBy(t => t.Id).ToList();

    public TaskItem Add(string title)
    {
        var task = new TaskItem { Title = title.Trim() };
        db.Tasks.Add(task);
        db.SaveChanges();
        return task;
    }

    public TaskItem? Toggle(int id)
    {
        var task = db.Tasks.Find(id);
        if (task is null) return null;
        task.IsDone = !task.IsDone;
        db.SaveChanges();
        return task;
    }

    public TaskItem? Update(int id, string title)
    {
        var task = db.Tasks.Find(id);
        if (task is null) return null;
        task.Title = title.Trim();
        db.SaveChanges();
        return task;
    }
}
