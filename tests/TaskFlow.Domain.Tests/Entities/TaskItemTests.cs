using FluentAssertions;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Exceptions;

namespace TaskFlow.Domain.Tests.Entities;

public class TaskItemTests
{
    private static TaskItem MakeTask(string title = "Test Task") =>
        TaskItem.Create(title, "desc", TaskPriority.Medium, null, Guid.NewGuid());

    [Fact]
    public void Create_WithValidTitle_ReturnsTaskWithPendingStatus()
    {
        //Act
        var task = MakeTask("Buy groceries");

        //Assert
        task.Title.Should().Be("Buy groceries");
        task.Status.Should().Be(TaskItemStatus.Pending);
    }

    [Fact]
    public void Create_WithEmptyTitle_ThrowsDomainException()
    {
        //Act
        var act = () => TaskItem.Create("   ", null, TaskPriority.Low, null, Guid.NewGuid());

        //Assert
        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Complete_SetsStatusToCompleted()
    {
        //Arrange
        var task = MakeTask();

        //Act
        task.Complete();

        //Assert
        task.Status.Should().Be(TaskItemStatus.Completed);
    }

    [Fact]
    public void Complete_WhenAlreadyCompleted_ThrowsDomainException()
    {
        //Arrange
        var task = MakeTask();
        task.Complete();

        //Act
        var act = () => task.Complete();

        //Assert
        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void MarkInProgress_SetsStatusToInProgress()
    {
        //Arrange
        var task = MakeTask();

        //Act
        task.MarkInProgress();

        //Assert
        task.Status.Should().Be(TaskItemStatus.InProgress);
    }

    [Fact]
    public void MarkInProgress_WhenCompleted_ThrowsDomainException()
    {
        //Arrange
        var task = MakeTask();
        task.Complete();

        //Act
        var act = () => task.MarkInProgress();

        //Assert
        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Update_ChangesTitle()
    {
        //Arrange
        var task = MakeTask("Old title");

        //Act
        task.Update("New title", null, TaskPriority.High, null);

        //Assert
        task.Title.Should().Be("New title");
        task.Priority.Should().Be(TaskPriority.High);
    }

    [Fact]
    public void Update_WhenCompleted_ThrowsDomainException()
    {
        //Arrange
        var task = MakeTask();
        task.Complete();

        //Act
        var act = () => task.Update("x", null, TaskPriority.Low, null);

        //Assert
        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void EnsureOwnedBy_WithCorrectUserId_DoesNotThrow()
    {
        //Arrange
        var userId = Guid.NewGuid();
        var task = TaskItem.Create("T", null, TaskPriority.Low, null, userId);

        //Act
        var act = () => task.EnsureOwnedBy(userId);

        //Assert
        act.Should().NotThrow();
    }

    [Fact]
    public void EnsureOwnedBy_WithWrongUserId_ThrowsUnauthorizedTaskAccessException()
    {
        //Arrange
        var task = TaskItem.Create("T", null, TaskPriority.Low, null, Guid.NewGuid());

        //Act
        var act = () => task.EnsureOwnedBy(Guid.NewGuid());

        //Assert
        act.Should().Throw<UnauthorizedTaskAccessException>();
    }

    [Fact]
    public void Create_SetsCreatedAtAndUpdatedAtToUtcNow()
    {
        //Arrange
        var before = DateTime.UtcNow.AddSeconds(-1);

        //Act
        var task = MakeTask();

        //Assert
        task.CreatedAt.Should().BeAfter(before);
        task.UpdatedAt.Should().BeAfter(before);
    }

    [Fact]
    public void Update_ChangesUpdatedAt()
    {
        //Arrange
        var task = MakeTask();
        var created = task.UpdatedAt;
        System.Threading.Thread.Sleep(10);

        //Act
        task.Update("New", null, TaskPriority.Low, null);

        //Assert
        task.UpdatedAt.Should().BeAfter(created);
    }
}
