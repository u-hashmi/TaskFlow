using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FluentAssertions;

namespace TaskFlow.API.Tests.Controllers;

public class TaskIntegrationTests : IClassFixture<TestWebAppFactory>
{
    private readonly HttpClient _client;

    public TaskIntegrationTests(TestWebAppFactory factory) =>
        _client = factory.CreateClient();

    private void SetToken(string token) =>
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

    private async Task<string> RegisterAndLoginAsync()
    {
        var email = $"task{Guid.NewGuid():N}@test.com";
        var res = await _client.PostAsJsonAsync("api/auth/register",
            new { username = "tuser", email, password = "Password123!" });
        var body = await res.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();
        return body.GetProperty("accessToken").GetString()!;
    }

    [Fact]
    public async Task CreateTask_WithValidToken_Returns201()
    {
        //Arrange
        SetToken(await RegisterAndLoginAsync());

        //Act
        var res = await _client.PostAsJsonAsync("api/tasks",
            new { title = "Buy groceries", description = "From store", priority = "Medium" });

        //Assert
        res.StatusCode.Should().Be(HttpStatusCode.Created);
        var body = await res.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();
        body.GetProperty("title").GetString().Should().Be("Buy groceries");
        body.GetProperty("status").GetString().Should().Be("Pending");
    }

    [Fact]
    public async Task GetTasks_ReturnsOnlyCurrentUserTasks()
    {
        //Arrange
        var token1 = await RegisterAndLoginAsync();
        var token2 = await RegisterAndLoginAsync();
        SetToken(token1);
        await _client.PostAsJsonAsync("api/tasks", new { title = "User1 Task", priority = "Low" });

        //Act
        SetToken(token2);
        var res = await _client.GetAsync("api/tasks");
        var body = await res.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();
        var tasks = body.GetProperty("tasks").EnumerateArray().ToList();

        //Assert
        tasks.Should().NotContain(t => t.GetProperty("title").GetString() == "User1 Task");
    }

    [Fact]
    public async Task GetTask_OwnTask_Returns200()
    {
        //Arrange
        SetToken(await RegisterAndLoginAsync());
        var createRes = await _client.PostAsJsonAsync("api/tasks",
            new { title = "My Task", priority = "High" });
        var created = await createRes.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();
        var taskId = created.GetProperty("id").GetString();

        //Act
        var res = await _client.GetAsync($"api/tasks/{taskId}");

        //Assert
        res.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetTask_OtherUserTask_ReturnsForbid()
    {
        //Arrange
        var token1 = await RegisterAndLoginAsync();
        var token2 = await RegisterAndLoginAsync();
        SetToken(token1);
        var createRes = await _client.PostAsJsonAsync("api/tasks",
            new { title = "User1 Task", priority = "Low" });
        var created = await createRes.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();
        var taskId = created.GetProperty("id").GetString();

        //Act
        SetToken(token2);
        var res = await _client.GetAsync($"api/tasks/{taskId}");

        //Assert
        res.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task UpdateTask_OwnTask_Returns200()
    {
        //Arrange
        SetToken(await RegisterAndLoginAsync());
        var createRes = await _client.PostAsJsonAsync("api/tasks",
            new { title = "Original", priority = "Low" });
        var created = await createRes.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();
        var taskId = created.GetProperty("id").GetString();

        //Act
        var res = await _client.PutAsJsonAsync($"api/tasks/{taskId}",
            new { title = "Updated", priority = "High" });

        //Assert
        res.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await res.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();
        body.GetProperty("title").GetString().Should().Be("Updated");
        body.GetProperty("priority").GetString().Should().Be("High");
    }

    [Fact]
    public async Task DeleteTask_OwnTask_Returns204()
    {
        //Arrange
        SetToken(await RegisterAndLoginAsync());
        var createRes = await _client.PostAsJsonAsync("api/tasks",
            new { title = "To Delete", priority = "Low" });
        var created = await createRes.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();
        var taskId = created.GetProperty("id").GetString();

        //Act
        var res = await _client.DeleteAsync($"api/tasks/{taskId}");

        //Assert
        res.StatusCode.Should().Be(HttpStatusCode.NoContent);
        var getRes = await _client.GetAsync($"api/tasks/{taskId}");
        getRes.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task CompleteTask_OwnTask_Returns200WithCompletedStatus()
    {
        //Arrange
        SetToken(await RegisterAndLoginAsync());
        var createRes = await _client.PostAsJsonAsync("api/tasks",
            new { title = "Finish report", priority = "High" });
        var created = await createRes.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();
        var taskId = created.GetProperty("id").GetString();

        //Act
        var res = await _client.PatchAsJsonAsync($"api/tasks/{taskId}/complete", new { });

        //Assert
        res.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await res.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();
        body.GetProperty("status").GetString().Should().Be("Completed");
    }

    [Fact]
    public async Task GetTasks_WithSearchFilter_ReturnsFilteredResults()
    {
        //Arrange
        SetToken(await RegisterAndLoginAsync());
        await _client.PostAsJsonAsync("api/tasks", new { title = "Buy milk", priority = "Low" });
        await _client.PostAsJsonAsync("api/tasks", new { title = "Buy bread", priority = "Low" });
        await _client.PostAsJsonAsync("api/tasks", new { title = "Exercise", priority = "Medium" });

        //Act
        var res = await _client.GetAsync("api/tasks?search=Buy");
        var body = await res.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();
        var tasks = body.GetProperty("tasks").EnumerateArray().ToList();

        //Assert
        tasks.Should().HaveCount(2);
    }

    [Fact]
    public async Task CompleteTask_AlreadyCompleted_Returns400()
    {
        //Arrange
        SetToken(await RegisterAndLoginAsync());
        var createRes = await _client.PostAsJsonAsync("api/tasks",
            new { title = "Task", priority = "Low" });
        var created = await createRes.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();
        var taskId = created.GetProperty("id").GetString();
        await _client.PatchAsJsonAsync($"api/tasks/{taskId}/complete", new { });

        //Act
        var res = await _client.PatchAsJsonAsync($"api/tasks/{taskId}/complete", new { });

        //Assert
        res.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
