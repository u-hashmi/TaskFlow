using MediatR;
using TaskFlow.Application.Common;
using TaskFlow.Application.DTOs;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Repositories;

namespace TaskFlow.Application.Commands.Tasks;

public record CreateTaskCommand(string Title, string? Description, string Priority, DateTime? DueDate, Guid UserId) : IRequest<TaskDto>;

public class CreateTaskCommandHandler(ITaskRepository tasks) : IRequestHandler<CreateTaskCommand, TaskDto>
{
    public async Task<TaskDto> Handle(CreateTaskCommand cmd, CancellationToken ct)
    {
        var priority = Enum.Parse<TaskPriority>(cmd.Priority, ignoreCase: true);
        var task = TaskItem.Create(cmd.Title, cmd.Description, priority, cmd.DueDate, cmd.UserId);
        await tasks.AddAsync(task, ct);
        return task.ToDto();
    }
}
