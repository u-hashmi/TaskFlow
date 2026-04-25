using FluentAssertions;
using Moq;
using TaskFlow.Application.Commands.Tasks;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Repositories;

namespace TaskFlow.Application.Tests.Commands;

public class CreateTaskCommandHandlerTests
{
    private readonly Mock<ITaskRepository> _taskRepo = new();
    private readonly CreateTaskCommandHandler _handler;

    public CreateTaskCommandHandlerTests() =>
        _handler = new CreateTaskCommandHandler(_taskRepo.Object);

    [Fact]
    public async Task Handle_ValidCommand_AddsTaskAndReturnsDto()
    {
        //Arrange
        var userId = Guid.NewGuid();
        var cmd = new CreateTaskCommand("Buy milk", "From store", "High", null, userId);

        //Act
        var result = await _handler.Handle(cmd, CancellationToken.None);

        //Assert
        result.Should().NotBeNull();
        result.Title.Should().Be("Buy milk");
        result.Priority.Should().Be("High");
        result.Status.Should().Be("Pending");
        result.UserId.Should().Be(userId);
        _taskRepo.Verify(r => r.AddAsync(It.IsAny<TaskItem>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_InvalidPriority_ThrowsArgumentException()
    {
        //Arrange
        var cmd = new CreateTaskCommand("Task", null, "InvalidPriority", null, Guid.NewGuid());

        //Act
        var act = async () => await _handler.Handle(cmd, CancellationToken.None);

        //Assert
        await act.Should().ThrowAsync<ArgumentException>();
    }

    [Fact]
    public async Task Handle_EmptyTitle_ThrowsDomainException()
    {
        //Arrange
        var cmd = new CreateTaskCommand("", null, "Low", null, Guid.NewGuid());

        //Act
        var act = async () => await _handler.Handle(cmd, CancellationToken.None);

        //Assert
        await act.Should().ThrowAsync<Exception>();
    }

    [Fact]
    public async Task Handle_WithDueDate_SetsCorrectDueDate()
    {
        //Arrange
        var dueDate = DateTime.UtcNow.AddDays(7);
        var cmd = new CreateTaskCommand("Task", null, "Medium", dueDate, Guid.NewGuid());

        //Act
        var result = await _handler.Handle(cmd, CancellationToken.None);

        //Assert
        result.DueDate.Should().BeCloseTo(dueDate, TimeSpan.FromSeconds(1));
    }
}
