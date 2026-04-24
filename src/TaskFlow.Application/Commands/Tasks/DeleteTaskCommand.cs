using MediatR;
using TaskFlow.Domain.Exceptions;
using TaskFlow.Domain.Repositories;

namespace TaskFlow.Application.Commands.Tasks;

public record DeleteTaskCommand(Guid TaskId, Guid RequestingUserId) : IRequest;

public class DeleteTaskCommandHandler(ITaskRepository tasks) : IRequestHandler<DeleteTaskCommand>
{
    public async Task Handle(DeleteTaskCommand cmd, CancellationToken ct)
    {
        var task = await tasks.GetByIdAsync(cmd.TaskId, ct)
            ?? throw new TaskNotFoundException(cmd.TaskId);

        task.EnsureOwnedBy(cmd.RequestingUserId);
        await tasks.DeleteAsync(task, ct);
    }
}
