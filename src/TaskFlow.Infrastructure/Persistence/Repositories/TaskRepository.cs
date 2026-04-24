using Microsoft.EntityFrameworkCore;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Repositories;

namespace TaskFlow.Infrastructure.Persistence.Repositories;

public class TaskRepository(AppDbContext db) : ITaskRepository
{
    public Task<TaskItem?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        db.Tasks.FirstOrDefaultAsync(t => t.Id == id, ct);

    public async Task<IReadOnlyList<TaskItem>> GetByUserIdAsync(Guid userId, string? search, TaskItemStatus? status, TaskPriority? priority, CancellationToken ct = default)
    {
        var query = db.Tasks.Where(t => t.UserId == userId);
        return await ApplyFilters(query, search, status, priority).ToListAsync(ct);
    }

    public async Task<IReadOnlyList<TaskItem>> GetAllAsync(string? search, TaskItemStatus? status, TaskPriority? priority, CancellationToken ct = default)
    {
        return await ApplyFilters(db.Tasks, search, status, priority).ToListAsync(ct);
    }

    public async Task AddAsync(TaskItem task, CancellationToken ct = default)
    {
        db.Tasks.Add(task);
        await db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(TaskItem task, CancellationToken ct = default)
    {
        db.Tasks.Update(task);
        await db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(TaskItem task, CancellationToken ct = default)
    {
        db.Tasks.Remove(task);
        await db.SaveChangesAsync(ct);
    }

    private static IQueryable<TaskItem> ApplyFilters(IQueryable<TaskItem> q, string? search, TaskItemStatus? status, TaskPriority? priority)
    {
        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(t => t.Title.Contains(search) || (t.Description != null && t.Description.Contains(search)));
        if (status.HasValue)
            q = q.Where(t => t.Status == status.Value);
        if (priority.HasValue)
            q = q.Where(t => t.Priority == priority.Value);
        return q.OrderByDescending(t => t.CreatedAt);
    }
}
