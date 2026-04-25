using System.Net;
using System.Net.Http.Json;
using FluentAssertions;

namespace TaskFlow.API.Tests.Controllers;

public class AuthIntegrationTests : IClassFixture<TestWebAppFactory>
{
    private readonly HttpClient _client;

    public AuthIntegrationTests(TestWebAppFactory factory) =>
        _client = factory.CreateClient();

    [Fact]
    public async Task Register_WithValidData_Returns200AndTokens()
    {
        //Arrange
        var payload = new
        {
            username = "newuser",
            email = $"new{Guid.NewGuid():N}@test.com",
            password = "Password123!"
        };

        //Act
        var res = await _client.PostAsJsonAsync("api/auth/register", payload);

        //Assert
        res.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await res.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();
        body.GetProperty("accessToken").GetString().Should().NotBeNullOrEmpty();
        body.GetProperty("refreshToken").GetString().Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task Register_DuplicateEmail_Returns409()
    {
        //Arrange
        var email = $"dup{Guid.NewGuid():N}@test.com";
        await _client.PostAsJsonAsync("api/auth/register",
            new { username = "u1", email, password = "Password123!" });

        //Act
        var res = await _client.PostAsJsonAsync("api/auth/register",
            new { username = "u2", email, password = "Password456!" });

        //Assert
        res.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Login_WithValidCredentials_Returns200AndTokens()
    {
        //Arrange
        var email = $"login{Guid.NewGuid():N}@test.com";
        await _client.PostAsJsonAsync("api/auth/register",
            new { username = "loginuser", email, password = "Password123!" });

        //Act
        var res = await _client.PostAsJsonAsync("api/auth/login",
            new { email, password = "Password123!" });

        //Assert
        res.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await res.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();
        body.GetProperty("accessToken").GetString().Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task Login_WithWrongPassword_Returns401()
    {
        //Arrange
        var email = $"wrong{Guid.NewGuid():N}@test.com";
        await _client.PostAsJsonAsync("api/auth/register",
            new { username = "u", email, password = "Password123!" });

        //Act
        var res = await _client.PostAsJsonAsync("api/auth/login",
            new { email, password = "WrongPassword!" });

        //Assert
        res.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Login_UnknownEmail_Returns401()
    {
        //Act
        var res = await _client.PostAsJsonAsync("api/auth/login",
            new { email = "nobody@test.com", password = "any" });

        //Assert
        res.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Refresh_WithValidToken_Returns200()
    {
        //Arrange
        var email = $"refresh{Guid.NewGuid():N}@test.com";
        var regRes = await _client.PostAsJsonAsync("api/auth/register",
            new { username = "u", email, password = "Password123!" });
        var body = await regRes.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();
        var refreshToken = body.GetProperty("refreshToken").GetString()!;

        //Act
        var res = await _client.PostAsJsonAsync("api/auth/refresh", new { refreshToken });

        //Assert
        res.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task AccessProtectedEndpoint_WithoutToken_Returns401()
    {
        //Act
        var res = await _client.GetAsync("api/tasks");

        //Assert
        res.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}
