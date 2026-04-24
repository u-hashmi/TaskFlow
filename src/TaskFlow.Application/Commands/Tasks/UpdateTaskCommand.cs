using MediatR;
using TaskFlow.Application.Common;
using TaskFlow.Application.DTOs;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Exceptions;
using TaskFlow.Domain.Repositories;

namespace TaskFlow.Application.Commands.Tasks;

public record UpdateTaskCommand(Guid TaskId, string Title, string? Description, string Priority, DateTime? DueDate, Guid RequestingUserId) : IRequest<TaskDto>;

public class UpdateTaskCommandHandler(ITaskRepository tasks) : IRequestHandler<UpdateTaskCommand, TaskDto>
{
    public async Task<TaskDto> Handle(UpdateTaskCommand cmd, CancellationToken ct)
    {
        var task = await tasks.GetByIdAsync(cmd.TaskId, ct)
            ?? throw new TaskNotFoundException(cmd.TaskId);

        task.EnsureOwnedBy(cmd.RequestingUserId);

        var priority = Enum.Parse<TaskPriority>(cmd.Priority, ignoreCase: true);
        task.Update(cmd.Title, cmd.Description, priority, cmd.DueDate);
        await tasks.UpdateAsync(task, ct);
        return task.ToDto();
    }
}
