namespace TaskFlow.Domain.Entities;

public class AuditLog
{
    public Guid Id { get; private set; }
    public string Action { get; private set; } = string.Empty;
    public string EntityType { get; private set; } = string.Empty;
    public string? EntityId { get; private set; }
    public Guid? UserId { get; private set; }
    public string? Username { get; private set; }
    public DateTime Timestamp { get; private set; }
    public string? Details { get; private set; }

    private AuditLog() { }

    public static AuditLog Create(string action, string entityType, string? entityId, Guid? userId, string? username, string? details = null)
    {
        return new AuditLog
        {
            Id = Guid.NewGuid(),
            Action = action,
            EntityType = entityType,
            EntityId = entityId,
            UserId = userId,
            Username = username,
            Timestamp = DateTime.UtcNow,
            Details = details
        };
    }
}
