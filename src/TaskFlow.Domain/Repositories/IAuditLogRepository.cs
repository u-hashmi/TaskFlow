using TaskFlow.Domain.Entities;

namespace TaskFlow.Domain.Repositories;

public interface IAuditLogRepository
{
    Task<IReadOnlyList<AuditLog>> GetAllAsync(int page, int pageSize, CancellationToken ct = default);
    Task AddAsync(AuditLog log, CancellationToken ct = default);
}
