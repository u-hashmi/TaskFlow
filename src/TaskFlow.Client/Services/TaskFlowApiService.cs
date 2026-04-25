using System.Net.Http.Headers;
using System.Net.Http.Json;
using TaskFlow.Application.DTOs;

namespace TaskFlow.Client.Services;

public class TaskFlowApiService(HttpClient http) : ITaskFlowApiService
{
    public void SetToken(string? token)
    {
        http.DefaultRequestHeaders.Authorization = token is null
            ? null
            : new AuthenticationHeaderValue("Bearer", token);
    }

    public Task<AuthResponse?> RegisterAsync(RegisterRequest req) =>
        http.PostAsJsonAsync("api/auth/register", req).ContinueWith(t => t.Result.IsSuccessStatusCode
            ? t.Result.Content.ReadFromJsonAsync<AuthResponse>().Result : null);

    public Task<AuthResponse?> LoginAsync(LoginRequest req) =>
        PostAndRead<AuthResponse>("api/auth/login", req);

    public Task<AuthResponse?> RefreshAsync(string refreshToken) =>
        PostAndRead<AuthResponse>("api/auth/refresh", new RefreshRequest(refreshToken));

    public async Task<TaskListResponse?> GetTasksAsync(string? search = null, string? status = null, string? priority = null)
    {
        var qs = BuildQuery(("search", search), ("status", status), ("priority", priority));
        var res = await http.GetAsync($"api/tasks{qs}");
        return res.IsSuccessStatusCode ? await res.Content.ReadFromJsonAsync<TaskListResponse>() : null;
    }

    public async Task<TaskDto?> GetTaskAsync(Guid id)
    {
        var res = await http.GetAsync($"api/tasks/{id}");
        return res.IsSuccessStatusCode ? await res.Content.ReadFromJsonAsync<TaskDto>() : null;
    }

    public Task<TaskDto?> CreateTaskAsync(CreateTaskRequest req) =>
        PostAndRead<TaskDto>("api/tasks", req);

    public async Task<TaskDto?> UpdateTaskAsync(Guid id, UpdateTaskRequest req)
    {
        var res = await http.PutAsJsonAsync($"api/tasks/{id}", req);
        return res.IsSuccessStatusCode ? await res.Content.ReadFromJsonAsync<TaskDto>() : null;
    }

    public async Task<bool> DeleteTaskAsync(Guid id)
    {
        var res = await http.DeleteAsync($"api/tasks/{id}");
        return res.IsSuccessStatusCode;
    }

    public async Task<TaskDto?> CompleteTaskAsync(Guid id)
    {
        var res = await http.PatchAsJsonAsync($"api/tasks/{id}/complete", new { });
        return res.IsSuccessStatusCode ? await res.Content.ReadFromJsonAsync<TaskDto>() : null;
    }

    public Task<IReadOnlyList<UserDto>?> GetUsersAsync() =>
        http.GetFromJsonAsync<IReadOnlyList<UserDto>>("api/admin/users");

    public async Task<UserDto?> ChangeRoleAsync(Guid userId, ChangeRoleRequest req)
    {
        var res = await http.PutAsJsonAsync($"api/admin/users/{userId}/role", req);
        return res.IsSuccessStatusCode ? await res.Content.ReadFromJsonAsync<UserDto>() : null;
    }

    public Task<IReadOnlyList<AuditLogDto>?> GetAuditLogsAsync(int page = 1) =>
        http.GetFromJsonAsync<IReadOnlyList<AuditLogDto>>($"api/admin/audit-logs?page={page}");

    private async Task<T?> PostAndRead<T>(string url, object body)
    {
        var res = await http.PostAsJsonAsync(url, body);
        return res.IsSuccessStatusCode ? await res.Content.ReadFromJsonAsync<T>() : default;
    }

    private static string BuildQuery(params (string key, string? value)[] pairs)
    {
        var parts = pairs.Where(p => p.value is not null).Select(p => $"{p.key}={Uri.EscapeDataString(p.value!)}");
        var qs = string.Join("&", parts);
        return qs.Length > 0 ? "?" + qs : "";
    }
}
