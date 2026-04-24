using FluentAssertions;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Domain.Tests.Entities;

public class UserTests
{
    [Fact]
    public void Create_NormalizesEmailToLowercase()
    {
        var user = User.Create("alice", "Alice@Example.COM", "hash");
        user.Email.Should().Be("alice@example.com");
    }

    [Fact]
    public void Create_DefaultsRoleToUser()
    {
        var user = User.Create("bob", "bob@test.com", "hash");
        user.Role.Should().Be(UserRole.User);
    }

    [Fact]
    public void SetRefreshToken_StoresTokenAndExpiry()
    {
        var user = User.Create("alice", "alice@test.com", "hash");
        var expiry = DateTime.UtcNow.AddDays(7);
        user.SetRefreshToken("mytoken", expiry);
        user.RefreshToken.Should().Be("mytoken");
        user.RefreshTokenExpiry.Should().BeCloseTo(expiry, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void IsRefreshTokenValid_WithValidToken_ReturnsTrue()
    {
        var user = User.Create("alice", "alice@test.com", "hash");
        user.SetRefreshToken("validtoken", DateTime.UtcNow.AddDays(1));
        user.IsRefreshTokenValid("validtoken").Should().BeTrue();
    }

    [Fact]
    public void IsRefreshTokenValid_WithExpiredToken_ReturnsFalse()
    {
        var user = User.Create("alice", "alice@test.com", "hash");
        user.SetRefreshToken("token", DateTime.UtcNow.AddMinutes(-1));
        user.IsRefreshTokenValid("token").Should().BeFalse();
    }

    [Fact]
    public void IsRefreshTokenValid_WithWrongToken_ReturnsFalse()
    {
        var user = User.Create("alice", "alice@test.com", "hash");
        user.SetRefreshToken("correct", DateTime.UtcNow.AddDays(1));
        user.IsRefreshTokenValid("wrong").Should().BeFalse();
    }

    [Fact]
    public void RevokeRefreshToken_ClearsToken()
    {
        var user = User.Create("alice", "alice@test.com", "hash");
        user.SetRefreshToken("token", DateTime.UtcNow.AddDays(1));
        user.RevokeRefreshToken();
        user.RefreshToken.Should().BeNull();
        user.RefreshTokenExpiry.Should().BeNull();
    }

    [Fact]
    public void ChangeRole_UpdatesRole()
    {
        var user = User.Create("admin", "admin@test.com", "hash");
        user.ChangeRole(UserRole.Admin);
        user.Role.Should().Be(UserRole.Admin);
    }
}
