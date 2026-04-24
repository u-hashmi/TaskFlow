using System.Security.Claims;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Repositories;

namespace TaskFlow.API.Middleware;

public class AuditMiddleware(RequestDelegate next)
{
    private static readonly HashSet<string> MutatingMethods = ["POST", "PUT", "PATCH", "DELETE"];

    public async Task InvokeAsync(HttpContext ctx, IAuditLogRepository auditLogs)
    {
        await next(ctx);

        if (!MutatingMethods.Contains(ctx.Request.Method) || ctx.Response.StatusCode >= 500)
            return;

        var userId = ctx.User.FindFirstValue(ClaimTypes.NameIdentifier);
        var username = ctx.User.FindFirstValue(ClaimTypes.Name);
        var path = ctx.Request.Path.Value ?? "/";
        var segments = path.Trim('/').Split('/');
        var entityType = segments.Length > 2 ? segments[2] : "unknown";
        var entityId = segments.Length > 3 ? segments[3] : null;

        var log = AuditLog.Create(
            action: ctx.Request.Method,
            entityType: entityType,
            entityId: entityId,
            userId: userId is null ? null : Guid.Parse(userId),
            username: username,
            details: $"{ctx.Request.Method} {path} → {ctx.Response.StatusCode}");

        await auditLogs.AddAsync(log);
    }
}
