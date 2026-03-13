using Microsoft.AspNetCore.Mvc;
using TaskService.Models;
using TaskService.Repositories;

namespace TaskService.Controllers;

[ApiController]
[Route("api/tasks")]
public sealed class TasksController : ControllerBase
{
    private readonly ITaskRepository _taskRepository;

    public TasksController(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    [HttpGet]
    public ActionResult<IReadOnlyList<BaseTask>> GetAll()
    {
        return Ok(_taskRepository.GetAll());
    }

    [HttpPost("bug")]
    public ActionResult<BugReportTask> CreateBugReport([FromBody] CreateBugReportRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return BadRequest("Title is required.");
        }

        var task = _taskRepository.AddBugReport(request.Title, request.SeverityLevel);
        return CreatedAtAction(nameof(GetAll), new { id = task.Id }, task);
    }

    [HttpPut("{id:guid}/complete")]
    public ActionResult<BaseTask> Complete(Guid id)
    {
        var task = _taskRepository.GetById(id);
        if (task is null)
        {
            return NotFound();
        }

        var completed = _taskRepository.Complete(id);
        if (!completed)
        {
            return Conflict("Task is already completed.");
        }

        return Ok(task);
    }
}

public sealed record CreateBugReportRequest(string Title, SeverityLevel SeverityLevel);
