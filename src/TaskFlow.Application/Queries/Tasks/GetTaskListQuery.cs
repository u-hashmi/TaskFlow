using MediatR;
using TaskFlow.Application.Common;
using TaskFlow.Application.DTOs;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Repositories;

namespace TaskFlow.Application.Queries.Tasks;

public record GetTaskListQuery(Guid UserId, string? Search, string? Status, string? Priority) : IRequest<TaskListResponse>;

public class GetTaskListQueryHandler(ITaskRepository tasks) : IRequestHandler<GetTaskListQuery, TaskListResponse>
{
    public async Task<TaskListResponse> Handle(GetTaskListQuery q, CancellationToken ct)
    {
        TaskItemStatus? status = q.Status is null ? null : Enum.Parse<TaskItemStatus>(q.Status, ignoreCase: true);
        TaskPriority? priority = q.Priority is null ? null : Enum.Parse<TaskPriority>(q.Priority, ignoreCase: true);

        var items = await tasks.GetByUserIdAsync(q.UserId, q.Search, status, priority, ct);
        return new TaskListResponse(items.Select(t => t.ToDto()).ToList(), items.Count);
    }
}
