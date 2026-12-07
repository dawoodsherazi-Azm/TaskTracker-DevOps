using Microsoft.AspNetCore.Mvc;
using TaskTracker.Api.Models;
using TaskTracker.Api.Services;

namespace TaskTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController(ITaskService tasks) : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<TaskItem>> GetAll() => Ok(tasks.GetAll());

    [HttpPost]
    public ActionResult<TaskItem> Create(CreateTaskRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
            return BadRequest("Title is required.");
        var created = tasks.Add(request.Title);
        return CreatedAtAction(nameof(GetAll), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public ActionResult<TaskItem> Update(int id, UpdateTaskRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
            return BadRequest("Title is required.");
        var task = tasks.Update(id, request.Title);
        return task is null ? NotFound() : Ok(task);
    }

    [HttpPut("{id:int}/toggle")]
    public ActionResult<TaskItem> Toggle(int id)
    {
        var task = tasks.Toggle(id);
        return task is null ? NotFound() : Ok(task);
    }
}
