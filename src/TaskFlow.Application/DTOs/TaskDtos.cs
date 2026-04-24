using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.DTOs;

public record TaskDto(
    Guid Id,
    string Title,
    string? Description,
    string Status,
    string Priority,
    DateTime? DueDate,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    Guid UserId);

public record CreateTaskRequest(string Title, string? Description, string Priority, DateTime? DueDate);

public record UpdateTaskRequest(string Title, string? Description, string Priority, DateTime? DueDate);

public record TaskListResponse(IReadOnlyList<TaskDto> Tasks, int Total);
