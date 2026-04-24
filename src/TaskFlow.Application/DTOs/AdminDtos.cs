namespace TaskFlow.Application.DTOs;

public record UserDto(Guid Id, string Username, string Email, string Role, DateTime CreatedAt);

public record AuditLogDto(Guid Id, string Action, string EntityType, string? EntityId, string? Username, DateTime Timestamp, string? Details);

public record ChangeRoleRequest(string Role);
