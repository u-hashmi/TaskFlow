using FluentAssertions;
using Moq;
using TaskFlow.Application.Commands.Auth;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Repositories;

namespace TaskFlow.Application.Tests.Commands;

public class RegisterUserCommandHandlerTests
{
    private readonly Mock<IUserRepository> _users = new();
    private readonly Mock<IPasswordHasher> _hasher = new();
    private readonly Mock<IJwtService> _jwt = new();
    private readonly RegisterUserCommandHandler _handler;

    public RegisterUserCommandHandlerTests()
    {
        _handler = new RegisterUserCommandHandler(_users.Object, _hasher.Object, _jwt.Object);
        _hasher.Setup(h => h.Hash(It.IsAny<string>())).Returns("hashedpw");
        _jwt.Setup(j => j.GenerateAccessToken(It.IsAny<User>())).Returns("access");
        _jwt.Setup(j => j.GenerateRefreshToken()).Returns("refresh");
    }

    [Fact]
    public async Task Handle_NewEmail_CreatesUserAndReturnsTokens()
    {
        _users.Setup(r => r.ExistsByEmailAsync("new@test.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var result = await _handler.Handle(
            new RegisterUserCommand("newuser", "new@test.com", "password123"), CancellationToken.None);

        result.AccessToken.Should().Be("access");
        result.RefreshToken.Should().Be("refresh");
        result.Username.Should().Be("newuser");
        _users.Verify(r => r.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_DuplicateEmail_ThrowsInvalidOperationException()
    {
        _users.Setup(r => r.ExistsByEmailAsync("taken@test.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var act = async () => await _handler.Handle(
            new RegisterUserCommand("user", "taken@test.com", "pw"), CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*already registered*");
    }

    [Fact]
    public async Task Handle_HashesPasswordBeforeSaving()
    {
        _users.Setup(r => r.ExistsByEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        await _handler.Handle(
            new RegisterUserCommand("user", "user@test.com", "plaintext"), CancellationToken.None);

        _hasher.Verify(h => h.Hash("plaintext"), Times.Once);
    }
}
