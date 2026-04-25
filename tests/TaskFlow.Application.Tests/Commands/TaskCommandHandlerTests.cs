using FluentAssertions;
using Moq;
using TaskFlow.Application.Commands.Tasks;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Exceptions;
using TaskFlow.Domain.Repositories;

namespace TaskFlow.Application.Tests.Commands;

public class TaskCommandHandlerTests
{
    private readonly Mock<ITaskRepository> _taskRepo = new();
    private readonly Guid _userId = Guid.NewGuid();

    private TaskItem MakeTask(Guid? userId = null)
    {
        var task = TaskItem.Create("My Task", "desc", TaskPriority.Medium, null, userId ?? _userId);
        return task;
    }

    [Fact]
    public async Task UpdateTask_ByOwner_UpdatesAndReturnsDto()
    {
        //Arrange
        var task = MakeTask();
        _taskRepo.Setup(r => r.GetByIdAsync(task.Id, It.IsAny<CancellationToken>())).ReturnsAsync(task);
        var handler = new UpdateTaskCommandHandler(_taskRepo.Object);

        //Act
        var result = await handler.Handle(
            new UpdateTaskCommand(task.Id, "Updated Title", null, "High", null, _userId), CancellationToken.None);

        //Assert
        result.Title.Should().Be("Updated Title");
        result.Priority.Should().Be("High");
        _taskRepo.Verify(r => r.UpdateAsync(task, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateTask_ByNonOwner_ThrowsUnauthorizedTaskAccessException()
    {
        //Arrange
        var task = MakeTask();
        _taskRepo.Setup(r => r.GetByIdAsync(task.Id, It.IsAny<CancellationToken>())).ReturnsAsync(task);
        var handler = new UpdateTaskCommandHandler(_taskRepo.Object);

        //Act
        var act = async () => await handler.Handle(
            new UpdateTaskCommand(task.Id, "x", null, "Low", null, Guid.NewGuid()), CancellationToken.None);

        //Assert
        await act.Should().ThrowAsync<UnauthorizedTaskAccessException>();
    }

    [Fact]
    public async Task UpdateTask_NotFound_ThrowsTaskNotFoundException()
    {
        //Arrange
        _taskRepo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((TaskItem?)null);
        var handler = new UpdateTaskCommandHandler(_taskRepo.Object);

        //Act
        var act = async () => await handler.Handle(
            new UpdateTaskCommand(Guid.NewGuid(), "x", null, "Low", null, _userId), CancellationToken.None);

        //Assert
        await act.Should().ThrowAsync<TaskNotFoundException>();
    }

    [Fact]
    public async Task DeleteTask_ByOwner_DeletesTask()
    {
        //Arrange
        var task = MakeTask();
        _taskRepo.Setup(r => r.GetByIdAsync(task.Id, It.IsAny<CancellationToken>())).ReturnsAsync(task);
        var handler = new DeleteTaskCommandHandler(_taskRepo.Object);

        //Act
        await handler.Handle(new DeleteTaskCommand(task.Id, _userId), CancellationToken.None);

        //Assert
        _taskRepo.Verify(r => r.DeleteAsync(task, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteTask_ByNonOwner_ThrowsUnauthorizedTaskAccessException()
    {
        //Arrange
        var task = MakeTask();
        _taskRepo.Setup(r => r.GetByIdAsync(task.Id, It.IsAny<CancellationToken>())).ReturnsAsync(task);
        var handler = new DeleteTaskCommandHandler(_taskRepo.Object);

        //Act
        var act = async () => await handler.Handle(
            new DeleteTaskCommand(task.Id, Guid.NewGuid()), CancellationToken.None);

        //Assert
        await act.Should().ThrowAsync<UnauthorizedTaskAccessException>();
    }

    [Fact]
    public async Task CompleteTask_ByOwner_MarksComplete()
    {
        //Arrange
        var task = MakeTask();
        _taskRepo.Setup(r => r.GetByIdAsync(task.Id, It.IsAny<CancellationToken>())).ReturnsAsync(task);
        var handler = new CompleteTaskCommandHandler(_taskRepo.Object);

        //Act
        var result = await handler.Handle(new CompleteTaskCommand(task.Id, _userId), CancellationToken.None);

        //Assert
        result.Status.Should().Be("Completed");
        _taskRepo.Verify(r => r.UpdateAsync(task, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CompleteTask_AlreadyCompleted_ThrowsDomainException()
    {
        //Arrange
        var task = MakeTask();
        task.Complete();
        _taskRepo.Setup(r => r.GetByIdAsync(task.Id, It.IsAny<CancellationToken>())).ReturnsAsync(task);
        var handler = new CompleteTaskCommandHandler(_taskRepo.Object);

        //Act
        var act = async () => await handler.Handle(
            new CompleteTaskCommand(task.Id, _userId), CancellationToken.None);

        //Assert
        await act.Should().ThrowAsync<Exception>().WithMessage("*already completed*");
    }
}
