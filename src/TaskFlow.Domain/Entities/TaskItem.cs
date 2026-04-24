using TaskFlow.Domain.Exceptions;

namespace TaskFlow.Domain.Entities;

public class TaskItem
{
    public Guid Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public TaskItemStatus Status { get; private set; }
    public TaskPriority Priority { get; private set; }
    public DateTime? DueDate { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }
    public Guid UserId { get; private set; }

    private TaskItem() { }

    public static TaskItem Create(string title, string? description, TaskPriority priority, DateTime? dueDate, Guid userId)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Task title cannot be empty.");

        var now = DateTime.UtcNow;
        return new TaskItem
        {
            Id = Guid.NewGuid(),
            Title = title.Trim(),
            Description = description?.Trim(),
            Status = TaskItemStatus.Pending,
            Priority = priority,
            DueDate = dueDate,
            CreatedAt = now,
            UpdatedAt = now,
            UserId = userId
        };
    }

    public void Update(string title, string? description, TaskPriority priority, DateTime? dueDate)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Task title cannot be empty.");
        if (Status == TaskItemStatus.Completed)
            throw new DomainException("Cannot update a completed task.");

        Title = title.Trim();
        Description = description?.Trim();
        Priority = priority;
        DueDate = dueDate;
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkInProgress()
    {
        if (Status == TaskItemStatus.Completed)
            throw new DomainException("Task is already completed.");
        Status = TaskItemStatus.InProgress;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Complete()
    {
        if (Status == TaskItemStatus.Completed)
            throw new DomainException("Task is already completed.");
        Status = TaskItemStatus.Completed;
        UpdatedAt = DateTime.UtcNow;
    }

    public void EnsureOwnedBy(Guid userId)
    {
        if (UserId != userId)
            throw new UnauthorizedTaskAccessException(Id);
    }
}

public enum TaskItemStatus { Pending, InProgress, Completed }
public enum TaskPriority { Low, Medium, High }
