using FluentAssertions;
using Moq;
using TaskFlow.Application.Commands.Auth;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Repositories;

namespace TaskFlow.Application.Tests.Commands;

public class RefreshTokenCommandHandlerTests
{
    private readonly Mock<IUserRepository> _users = new();
    private readonly Mock<IJwtService> _jwt = new();
    private readonly RefreshTokenCommandHandler _handler;

    public RefreshTokenCommandHandlerTests()
    {
        _handler = new RefreshTokenCommandHandler(_users.Object, _jwt.Object);
        _jwt.Setup(j => j.GenerateAccessToken(It.IsAny<User>())).Returns("new_access");
        _jwt.Setup(j => j.GenerateRefreshToken()).Returns("new_refresh");
    }

    [Fact]
    public async Task Handle_ValidRefreshToken_ReturnsNewTokens()
    {
        //Arrange
        var user = User.Create("alice", "alice@test.com", "hash");
        user.SetRefreshToken("valid_token", DateTime.UtcNow.AddDays(7));
        _users.Setup(r => r.GetByRefreshTokenAsync("valid_token", It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        //Act
        var result = await _handler.Handle(new RefreshTokenCommand("valid_token"), CancellationToken.None);

        //Assert
        result.AccessToken.Should().Be("new_access");
        result.RefreshToken.Should().Be("new_refresh");
        _users.Verify(r => r.UpdateAsync(user, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_TokenNotFound_ThrowsUnauthorizedAccessException()
    {
        //Arrange
        _users.Setup(r => r.GetByRefreshTokenAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        //Act
        var act = async () => await _handler.Handle(new RefreshTokenCommand("bad_token"), CancellationToken.None);

        //Assert
        await act.Should().ThrowAsync<UnauthorizedAccessException>();
    }

    [Fact]
    public async Task Handle_ExpiredToken_ThrowsUnauthorizedAccessException()
    {
        //Arrange
        var user = User.Create("alice", "alice@test.com", "hash");
        user.SetRefreshToken("expired_token", DateTime.UtcNow.AddMinutes(-1));
        _users.Setup(r => r.GetByRefreshTokenAsync("expired_token", It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        //Act
        var act = async () => await _handler.Handle(new RefreshTokenCommand("expired_token"), CancellationToken.None);

        //Assert
        await act.Should().ThrowAsync<UnauthorizedAccessException>();
    }
}
