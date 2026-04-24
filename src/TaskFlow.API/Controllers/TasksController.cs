using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Application.Commands.Tasks;
using TaskFlow.Application.DTOs;
using TaskFlow.Application.Queries.Tasks;
using TaskFlow.Domain.Exceptions;

namespace TaskFlow.API.Controllers;

[ApiController]
[Route("api/tasks")]
[Authorize]
public class TasksController(IMediator mediator) : ControllerBase
{
    private Guid CurrentUserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<ActionResult<TaskListResponse>> GetTasks(
        [FromQuery] string? search,
        [FromQuery] string? status,
        [FromQuery] string? priority,
        CancellationToken ct)
    {
        try
        {
            var result = await mediator.Send(new GetTaskListQuery(CurrentUserId, search, status, priority), ct);
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost]
    public async Task<ActionResult<TaskDto>> CreateTask(CreateTaskRequest req, CancellationToken ct)
    {
        try
        {
            var result = await mediator.Send(new CreateTaskCommand(req.Title, req.Description, req.Priority, req.DueDate, CurrentUserId), ct);
            return CreatedAtAction(nameof(GetTask), new { id = result.Id }, result);
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TaskDto>> GetTask(Guid id, CancellationToken ct)
    {
        try
        {
            var result = await mediator.Send(new GetTaskByIdQuery(id, CurrentUserId), ct);
            return Ok(result);
        }
        catch (TaskNotFoundException)
        {
            return NotFound();
        }
        catch (UnauthorizedTaskAccessException)
        {
            return Forbid();
        }
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<TaskDto>> UpdateTask(Guid id, UpdateTaskRequest req, CancellationToken ct)
    {
        try
        {
            var result = await mediator.Send(new UpdateTaskCommand(id, req.Title, req.Description, req.Priority, req.DueDate, CurrentUserId), ct);
            return Ok(result);
        }
        catch (TaskNotFoundException)
        {
            return NotFound();
        }
        catch (UnauthorizedTaskAccessException)
        {
            return Forbid();
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteTask(Guid id, CancellationToken ct)
    {
        try
        {
            await mediator.Send(new DeleteTaskCommand(id, CurrentUserId), ct);
            return NoContent();
        }
        catch (TaskNotFoundException)
        {
            return NotFound();
        }
        catch (UnauthorizedTaskAccessException)
        {
            return Forbid();
        }
    }

    [HttpPatch("{id:guid}/complete")]
    public async Task<ActionResult<TaskDto>> CompleteTask(Guid id, CancellationToken ct)
    {
        try
        {
            var result = await mediator.Send(new CompleteTaskCommand(id, CurrentUserId), ct);
            return Ok(result);
        }
        catch (TaskNotFoundException)
        {
            return NotFound();
        }
        catch (UnauthorizedTaskAccessException)
        {
            return Forbid();
        }
        catch (DomainException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
