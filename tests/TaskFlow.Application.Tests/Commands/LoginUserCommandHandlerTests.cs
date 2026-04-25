using FluentAssertions;
using Moq;
using TaskFlow.Application.Commands.Auth;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Repositories;

namespace TaskFlow.Application.Tests.Commands;

public class LoginUserCommandHandlerTests
{
    private readonly Mock<IUserRepository> _users = new();
    private readonly Mock<IPasswordHasher> _hasher = new();
    private readonly Mock<IJwtService> _jwt = new();
    private readonly LoginUserCommandHandler _handler;

    public LoginUserCommandHandlerTests()
    {
        _handler = new LoginUserCommandHandler(_users.Object, _hasher.Object, _jwt.Object);
    }

    [Fact]
    public async Task Handle_ValidCredentials_ReturnsAuthResponse()
    {
        //Arrange
        var user = User.Create("alice", "alice@test.com", "hashedpw");
        _users.Setup(r => r.GetByEmailAsync("alice@test.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _hasher.Setup(h => h.Verify("correct_pw", "hashedpw")).Returns(true);
        _jwt.Setup(j => j.GenerateAccessToken(user)).Returns("access_token");
        _jwt.Setup(j => j.GenerateRefreshToken()).Returns("refresh_token");

        //Act
        var result = await _handler.Handle(new LoginUserCommand("alice@test.com", "correct_pw"), CancellationToken.None);

        //Assert
        result.AccessToken.Should().Be("access_token");
        result.RefreshToken.Should().Be("refresh_token");
        result.Username.Should().Be("alice");
    }

    [Fact]
    public async Task Handle_UnknownEmail_ThrowsUnauthorizedAccessException()
    {
        //Arrange
        _users.Setup(r => r.GetByEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        //Act
        var act = async () => await _handler.Handle(
            new LoginUserCommand("unknown@test.com", "pw"), CancellationToken.None);

        //Assert
        await act.Should().ThrowAsync<UnauthorizedAccessException>();
    }

    [Fact]
    public async Task Handle_WrongPassword_ThrowsUnauthorizedAccessException()
    {
        //Arrange
        var user = User.Create("alice", "alice@test.com", "hashedpw");
        _users.Setup(r => r.GetByEmailAsync("alice@test.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _hasher.Setup(h => h.Verify("wrong_pw", "hashedpw")).Returns(false);

        //Act
        var act = async () => await _handler.Handle(
            new LoginUserCommand("alice@test.com", "wrong_pw"), CancellationToken.None);

        //Assert
        await act.Should().ThrowAsync<UnauthorizedAccessException>();
    }

    [Fact]
    public async Task Handle_ValidCredentials_UpdatesRefreshToken()
    {
        //Arrange
        var user = User.Create("alice", "alice@test.com", "hashedpw");
        _users.Setup(r => r.GetByEmailAsync("alice@test.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _hasher.Setup(h => h.Verify("pw", "hashedpw")).Returns(true);
        _jwt.Setup(j => j.GenerateRefreshToken()).Returns("new_refresh");

        //Act
        await _handler.Handle(new LoginUserCommand("alice@test.com", "pw"), CancellationToken.None);

        //Assert
        _users.Verify(r => r.UpdateAsync(user, It.IsAny<CancellationToken>()), Times.Once);
    }
}
