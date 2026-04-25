using FluentAssertions;
using Moq;
using TaskFlow.Application.Queries.Tasks;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Exceptions;
using TaskFlow.Domain.Repositories;

namespace TaskFlow.Application.Tests.Queries;

public class GetTaskByIdQueryHandlerTests
{
    private readonly Mock<ITaskRepository> _taskRepo = new();
    private readonly GetTaskByIdQueryHandler _handler;

    public GetTaskByIdQueryHandlerTests() =>
        _handler = new GetTaskByIdQueryHandler(_taskRepo.Object);

    [Fact]
    public async Task Handle_OwnedTask_ReturnsDto()
    {
        //Arrange
        var userId = Guid.NewGuid();
        var task = TaskItem.Create("My Task", null, TaskPriority.High, null, userId);
        _taskRepo.Setup(r => r.GetByIdAsync(task.Id, It.IsAny<CancellationToken>())).ReturnsAsync(task);

        //Act
        var result = await _handler.Handle(new GetTaskByIdQuery(task.Id, userId), CancellationToken.None);

        //Assert
        result.Id.Should().Be(task.Id);
        result.Title.Should().Be("My Task");
    }

    [Fact]
    public async Task Handle_TaskNotFound_ThrowsTaskNotFoundException()
    {
        //Arrange
        _taskRepo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((TaskItem?)null);

        //Act
        var act = async () => await _handler.Handle(
            new GetTaskByIdQuery(Guid.NewGuid(), Guid.NewGuid()), CancellationToken.None);

        //Assert
        await act.Should().ThrowAsync<TaskNotFoundException>();
    }

    [Fact]
    public async Task Handle_TaskOwnedByOtherUser_ThrowsUnauthorizedTaskAccessException()
    {
        //Arrange
        var task = TaskItem.Create("Other's Task", null, TaskPriority.Low, null, Guid.NewGuid());
        _taskRepo.Setup(r => r.GetByIdAsync(task.Id, It.IsAny<CancellationToken>())).ReturnsAsync(task);

        //Act
        var act = async () => await _handler.Handle(
            new GetTaskByIdQuery(task.Id, Guid.NewGuid()), CancellationToken.None);

        //Assert
        await act.Should().ThrowAsync<UnauthorizedTaskAccessException>();
    }
}
