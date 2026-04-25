using FluentAssertions;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Domain.Tests.Entities;

public class UserTests
{
    [Fact]
    public void Create_NormalizesEmailToLowercase()
    {
        //Act
        var user = User.Create("alice", "Alice@Example.COM", "hash");

        //Assert
        user.Email.Should().Be("alice@example.com");
    }

    [Fact]
    public void Create_DefaultsRoleToUser()
    {
        //Act
        var user = User.Create("bob", "bob@test.com", "hash");

        //Assert
        user.Role.Should().Be(UserRole.User);
    }

    [Fact]
    public void SetRefreshToken_StoresTokenAndExpiry()
    {
        //Arrange
        var user = User.Create("alice", "alice@test.com", "hash");
        var expiry = DateTime.UtcNow.AddDays(7);

        //Act
        user.SetRefreshToken("mytoken", expiry);

        //Assert
        user.RefreshToken.Should().Be("mytoken");
        user.RefreshTokenExpiry.Should().BeCloseTo(expiry, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void IsRefreshTokenValid_WithValidToken_ReturnsTrue()
    {
        //Arrange
        var user = User.Create("alice", "alice@test.com", "hash");
        user.SetRefreshToken("validtoken", DateTime.UtcNow.AddDays(1));

        //Act
        var result = user.IsRefreshTokenValid("validtoken");

        //Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void IsRefreshTokenValid_WithExpiredToken_ReturnsFalse()
    {
        //Arrange
        var user = User.Create("alice", "alice@test.com", "hash");
        user.SetRefreshToken("token", DateTime.UtcNow.AddMinutes(-1));

        //Act
        var result = user.IsRefreshTokenValid("token");

        //Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void IsRefreshTokenValid_WithWrongToken_ReturnsFalse()
    {
        //Arrange
        var user = User.Create("alice", "alice@test.com", "hash");
        user.SetRefreshToken("correct", DateTime.UtcNow.AddDays(1));

        //Act
        var result = user.IsRefreshTokenValid("wrong");

        //Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void RevokeRefreshToken_ClearsToken()
    {
        //Arrange
        var user = User.Create("alice", "alice@test.com", "hash");
        user.SetRefreshToken("token", DateTime.UtcNow.AddDays(1));

        //Act
        user.RevokeRefreshToken();

        //Assert
        user.RefreshToken.Should().BeNull();
        user.RefreshTokenExpiry.Should().BeNull();
    }

    [Fact]
    public void ChangeRole_UpdatesRole()
    {
        //Arrange
        var user = User.Create("admin", "admin@test.com", "hash");

        //Act
        user.ChangeRole(UserRole.Admin);

        //Assert
        user.Role.Should().Be(UserRole.Admin);
    }
}
