using TaskFlow.Application.DTOs;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Common;

public static class MappingExtensions
{
    public static TaskDto ToDto(this TaskItem t) =>
        new(t.Id, t.Title, t.Description, t.Status.ToString(), t.Priority.ToString(), t.DueDate, t.CreatedAt, t.UpdatedAt, t.UserId);

    public static UserDto ToDto(this User u) =>
        new(u.Id, u.Username, u.Email, u.Role.ToString(), u.CreatedAt);

    public static AuditLogDto ToDto(this AuditLog a) =>
        new(a.Id, a.Action, a.EntityType, a.EntityId, a.Username, a.Timestamp, a.Details);
}
