using FluentAssertions;
using Moq;
using TaskFlow.Application.Commands.Admin;
using TaskFlow.Application.Queries.Admin;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Repositories;

namespace TaskFlow.Application.Tests.Queries;

public class AdminHandlerTests
{
    private readonly Mock<IUserRepository> _users = new();
    private readonly Mock<IAuditLogRepository> _logs = new();

    [Fact]
    public async Task GetUsers_ReturnsAllUsersAsDtos()
    {
        //Arrange
        var userList = new List<User>
        {
            User.Create("alice", "alice@test.com", "hash"),
            User.Create("bob", "bob@test.com", "hash")
        };
        _users.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(userList);
        var handler = new GetUsersQueryHandler(_users.Object);

        //Act
        var result = await handler.Handle(new GetUsersQuery(), CancellationToken.None);

        //Assert
        result.Should().HaveCount(2);
        result[0].Username.Should().Be("alice");
        result[1].Username.Should().Be("bob");
    }

    [Fact]
    public async Task GetAuditLogs_ReturnsPagedLogsAsDtos()
    {
        //Arrange
        var logs = new List<AuditLog>
        {
            AuditLog.Create("POST", "Task", null, null, "alice"),
            AuditLog.Create("DELETE", "Task", "123", null, "bob")
        };
        _logs.Setup(r => r.GetAllAsync(1, 50, It.IsAny<CancellationToken>())).ReturnsAsync(logs);
        var handler = new GetAuditLogsQueryHandler(_logs.Object);

        //Act
        var result = await handler.Handle(new GetAuditLogsQuery(1, 50), CancellationToken.None);

        //Assert
        result.Should().HaveCount(2);
        result[0].Action.Should().Be("POST");
    }

    [Fact]
    public async Task ChangeUserRole_ValidUser_UpdatesRoleAndReturnsDto()
    {
        //Arrange
        var user = User.Create("alice", "alice@test.com", "hash");
        _users.Setup(r => r.GetByIdAsync(user.Id, It.IsAny<CancellationToken>())).ReturnsAsync(user);
        var handler = new ChangeUserRoleCommandHandler(_users.Object);

        //Act
        var result = await handler.Handle(new ChangeUserRoleCommand(user.Id, "Admin"), CancellationToken.None);

        //Assert
        result.Role.Should().Be("Admin");
        _users.Verify(r => r.UpdateAsync(user, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ChangeUserRole_UserNotFound_ThrowsInvalidOperationException()
    {
        //Arrange
        _users.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);
        var handler = new ChangeUserRoleCommandHandler(_users.Object);

        //Act
        var act = async () => await handler.Handle(
            new ChangeUserRoleCommand(Guid.NewGuid(), "Admin"), CancellationToken.None);

        //Assert
        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*not found*");
    }
}
