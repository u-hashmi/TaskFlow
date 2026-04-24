using MediatR;
using TaskFlow.Application.Common;
using TaskFlow.Application.DTOs;
using TaskFlow.Domain.Repositories;

namespace TaskFlow.Application.Queries.Admin;

public record GetAuditLogsQuery(int Page = 1, int PageSize = 50) : IRequest<IReadOnlyList<AuditLogDto>>;

public class GetAuditLogsQueryHandler(IAuditLogRepository logs) : IRequestHandler<GetAuditLogsQuery, IReadOnlyList<AuditLogDto>>
{
    public async Task<IReadOnlyList<AuditLogDto>> Handle(GetAuditLogsQuery q, CancellationToken ct)
    {
        var all = await logs.GetAllAsync(q.Page, q.PageSize, ct);
        return all.Select(a => a.ToDto()).ToList();
    }
}
