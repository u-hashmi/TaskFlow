using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TaskFlow.Domain.Entities;
using TaskFlow.Infrastructure.Persistence;
using TaskFlow.Infrastructure.Services;

namespace TaskFlow.API.Tests;

public class TestWebAppFactory : WebApplicationFactory<Program>
{
    // Keep the connection open for the lifetime of the factory so the
    // in-memory SQLite database is not dropped between requests.
    private readonly SqliteConnection _connection = new("Data Source=:memory:");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        _connection.Open();

        builder.ConfigureServices(services =>
        {
            // Remove all existing DbContext registrations (SQLite from production wiring)
            // so we can replace them with the shared in-memory SQLite connection.
            var toRemove = services
                .Where(d => d.ServiceType == typeof(DbContextOptions<AppDbContext>)
                         || d.ServiceType == typeof(AppDbContext))
                .ToList();
            foreach (var d in toRemove) services.Remove(d);

            // Re-register with the same provider (SQLite) but using the in-memory connection.
            // This avoids the "multiple database providers registered" error that arises when
            // mixing SQLite (production) and EF InMemory (test) providers.
            services.AddDbContext<AppDbContext>(opts => opts.UseSqlite(_connection));
        });

        builder.UseEnvironment("Testing");
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing) _connection.Dispose();
    }

    public async Task<(string AdminToken, string UserToken)> SeedAndGetTokensAsync()
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var hasher = new BcryptPasswordHasher();

        var admin = User.Create("admin", "admin@test.com", hasher.Hash("Admin123!"), UserRole.Admin);
        var user = User.Create("testuser", "user@test.com", hasher.Hash("User123!"));
        db.Users.AddRange(admin, user);

        var task1 = TaskItem.Create("Admin task", null, TaskPriority.High, null, admin.Id);
        var task2 = TaskItem.Create("User task", null, TaskPriority.Low, null, user.Id);
        db.Tasks.AddRange(task1, task2);
        await db.SaveChangesAsync();

        var client = CreateClient();
        var adminToken = await LoginAsync(client, "admin@test.com", "Admin123!");
        var userToken = await LoginAsync(client, "user@test.com", "User123!");
        return (adminToken, userToken);
    }

    private static async Task<string> LoginAsync(HttpClient client, string email, string password)
    {
        var res = await client.PostAsJsonAsync("api/auth/login", new { email, password });
        var body = await res.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();
        return body.GetProperty("accessToken").GetString()!;
    }
}
