using MediatR;
using TaskFlow.Application.Common;
using TaskFlow.Application.DTOs;
using TaskFlow.Domain.Exceptions;
using TaskFlow.Domain.Repositories;

namespace TaskFlow.Application.Commands.Tasks;

public record CompleteTaskCommand(Guid TaskId, Guid RequestingUserId) : IRequest<TaskDto>;

public class CompleteTaskCommandHandler(ITaskRepository tasks) : IRequestHandler<CompleteTaskCommand, TaskDto>
{
    public async Task<TaskDto> Handle(CompleteTaskCommand cmd, CancellationToken ct)
    {
        var task = await tasks.GetByIdAsync(cmd.TaskId, ct)
            ?? throw new TaskNotFoundException(cmd.TaskId);

        task.EnsureOwnedBy(cmd.RequestingUserId);
        task.Complete();
        await tasks.UpdateAsync(task, ct);
        return task.ToDto();
    }
}
