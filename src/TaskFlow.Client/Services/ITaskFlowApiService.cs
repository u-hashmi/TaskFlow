using TaskFlow.Application.DTOs;

namespace TaskFlow.Client.Services;

public interface ITaskFlowApiService
{
    Task<AuthResponse?> RegisterAsync(RegisterRequest req);
    Task<AuthResponse?> LoginAsync(LoginRequest req);
    Task<AuthResponse?> RefreshAsync(string refreshToken);
    Task<TaskListResponse?> GetTasksAsync(string? search = null, string? status = null, string? priority = null);
    Task<TaskDto?> GetTaskAsync(Guid id);
    Task<TaskDto?> CreateTaskAsync(CreateTaskRequest req);
    Task<TaskDto?> UpdateTaskAsync(Guid id, UpdateTaskRequest req);
    Task<bool> DeleteTaskAsync(Guid id);
    Task<TaskDto?> CompleteTaskAsync(Guid id);
    Task<IReadOnlyList<UserDto>?> GetUsersAsync();
    Task<UserDto?> ChangeRoleAsync(Guid userId, ChangeRoleRequest req);
    Task<IReadOnlyList<AuditLogDto>?> GetAuditLogsAsync(int page = 1);
}
