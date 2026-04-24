using TaskFlow.Domain.Entities;

namespace TaskFlow.Domain.Repositories;

public interface ITaskRepository
{
    Task<TaskItem?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<TaskItem>> GetByUserIdAsync(Guid userId, string? search, TaskItemStatus? status, TaskPriority? priority, CancellationToken ct = default);
    Task<IReadOnlyList<TaskItem>> GetAllAsync(string? search, TaskItemStatus? status, TaskPriority? priority, CancellationToken ct = default);
    Task AddAsync(TaskItem task, CancellationToken ct = default);
    Task UpdateAsync(TaskItem task, CancellationToken ct = default);
    Task DeleteAsync(TaskItem task, CancellationToken ct = default);
}
