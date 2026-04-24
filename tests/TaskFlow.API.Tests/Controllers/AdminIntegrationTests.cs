using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FluentAssertions;

namespace TaskFlow.API.Tests.Controllers;

public class AdminIntegrationTests : IClassFixture<TestWebAppFactory>
{
    private readonly HttpClient _client;

    public AdminIntegrationTests(TestWebAppFactory factory) =>
        _client = factory.CreateClient();

    private void SetToken(string token) =>
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

    private async Task<string> RegisterAndLoginAsync()
    {
        var email = $"user{Guid.NewGuid():N}@test.com";
        var res = await _client.PostAsJsonAsync("api/auth/register",
            new { username = "u", email, password = "Password123!" });
        var body = await res.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();
        return body.GetProperty("accessToken").GetString()!;
    }

    [Fact]
    public async Task GetUsers_AsNonAdmin_Returns403()
    {
        SetToken(await RegisterAndLoginAsync());
        var res = await _client.GetAsync("api/admin/users");
        res.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task GetAuditLogs_AsNonAdmin_Returns403()
    {
        SetToken(await RegisterAndLoginAsync());
        var res = await _client.GetAsync("api/admin/audit-logs");
        res.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task GetAuditLogs_WithoutToken_Returns401()
    {
        _client.DefaultRequestHeaders.Authorization = null;
        var res = await _client.GetAsync("api/admin/audit-logs");
        res.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task ChangeRole_AsNonAdmin_Returns403()
    {
        SetToken(await RegisterAndLoginAsync());
        var res = await _client.PutAsJsonAsync($"api/admin/users/{Guid.NewGuid()}/role",
            new { role = "Admin" });
        res.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task GetUsers_WithoutToken_Returns401()
    {
        _client.DefaultRequestHeaders.Authorization = null;
        var res = await _client.GetAsync("api/admin/users");
        res.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}
