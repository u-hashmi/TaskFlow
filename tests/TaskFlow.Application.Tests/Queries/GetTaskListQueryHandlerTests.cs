using FluentAssertions;
using Moq;
using TaskFlow.Application.Queries.Tasks;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Repositories;

namespace TaskFlow.Application.Tests.Queries;

public class GetTaskListQueryHandlerTests
{
    private readonly Mock<ITaskRepository> _taskRepo = new();
    private readonly GetTaskListQueryHandler _handler;

    public GetTaskListQueryHandlerTests() =>
        _handler = new GetTaskListQueryHandler(_taskRepo.Object);

    private static TaskItem MakeTask(string title, Guid userId) =>
        TaskItem.Create(title, null, TaskPriority.Medium, null, userId);

    [Fact]
    public async Task Handle_ReturnsUserTasks()
    {
        var userId = Guid.NewGuid();
        var tasks = new List<TaskItem> { MakeTask("Task 1", userId), MakeTask("Task 2", userId) };
        _taskRepo.Setup(r => r.GetByUserIdAsync(userId, null, null, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tasks);

        var result = await _handler.Handle(new GetTaskListQuery(userId, null, null, null), CancellationToken.None);

        result.Tasks.Should().HaveCount(2);
        result.Total.Should().Be(2);
    }

    [Fact]
    public async Task Handle_PassesSearchAndFilterToRepository()
    {
        var userId = Guid.NewGuid();
        _taskRepo.Setup(r => r.GetByUserIdAsync(userId, "milk", TaskItemStatus.Pending, TaskPriority.High, It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        await _handler.Handle(new GetTaskListQuery(userId, "milk", "Pending", "High"), CancellationToken.None);

        _taskRepo.Verify(r => r.GetByUserIdAsync(userId, "milk", TaskItemStatus.Pending, TaskPriority.High, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_InvalidStatus_ThrowsArgumentException()
    {
        var userId = Guid.NewGuid();
        var act = async () => await _handler.Handle(
            new GetTaskListQuery(userId, null, "InvalidStatus", null), CancellationToken.None);
        await act.Should().ThrowAsync<ArgumentException>();
    }

    [Fact]
    public async Task Handle_NullFilters_PassesNullToRepository()
    {
        var userId = Guid.NewGuid();
        _taskRepo.Setup(r => r.GetByUserIdAsync(userId, null, null, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        await _handler.Handle(new GetTaskListQuery(userId, null, null, null), CancellationToken.None);

        _taskRepo.Verify(r => r.GetByUserIdAsync(userId, null, null, null, It.IsAny<CancellationToken>()), Times.Once);
    }
}
