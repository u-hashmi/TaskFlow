using MediatR;
using TaskFlow.Application.Common;
using TaskFlow.Application.DTOs;
using TaskFlow.Domain.Exceptions;
using TaskFlow.Domain.Repositories;

namespace TaskFlow.Application.Queries.Tasks;

public record GetTaskByIdQuery(Guid TaskId, Guid RequestingUserId) : IRequest<TaskDto>;

public class GetTaskByIdQueryHandler(ITaskRepository tasks) : IRequestHandler<GetTaskByIdQuery, TaskDto>
{
    public async Task<TaskDto> Handle(GetTaskByIdQuery q, CancellationToken ct)
    {
        var task = await tasks.GetByIdAsync(q.TaskId, ct)
            ?? throw new TaskNotFoundException(q.TaskId);

        task.EnsureOwnedBy(q.RequestingUserId);
        return task.ToDto();
    }
}
