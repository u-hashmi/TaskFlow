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
        var task = MakeTask("Buy groceries");
        task.Title.Should().Be("Buy groceries");
        task.Status.Should().Be(TaskItemStatus.Pending);
    }

    [Fact]
    public void Create_WithEmptyTitle_ThrowsDomainException()
    {
        var act = () => TaskItem.Create("   ", null, TaskPriority.Low, null, Guid.NewGuid());
        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Complete_SetsStatusToCompleted()
    {
        var task = MakeTask();
        task.Complete();
        task.Status.Should().Be(TaskItemStatus.Completed);
    }

    [Fact]
    public void Complete_WhenAlreadyCompleted_ThrowsDomainException()
    {
        var task = MakeTask();
        task.Complete();
        var act = () => task.Complete();
        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void MarkInProgress_SetsStatusToInProgress()
    {
        var task = MakeTask();
        task.MarkInProgress();
        task.Status.Should().Be(TaskItemStatus.InProgress);
    }

    [Fact]
    public void MarkInProgress_WhenCompleted_ThrowsDomainException()
    {
        var task = MakeTask();
        task.Complete();
        var act = () => task.MarkInProgress();
        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Update_ChangesTitle()
    {
        var task = MakeTask("Old title");
        task.Update("New title", null, TaskPriority.High, null);
        task.Title.Should().Be("New title");
        task.Priority.Should().Be(TaskPriority.High);
    }

    [Fact]
    public void Update_WhenCompleted_ThrowsDomainException()
    {
        var task = MakeTask();
        task.Complete();
        var act = () => task.Update("x", null, TaskPriority.Low, null);
        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void EnsureOwnedBy_WithCorrectUserId_DoesNotThrow()
    {
        var userId = Guid.NewGuid();
        var task = TaskItem.Create("T", null, TaskPriority.Low, null, userId);
        var act = () => task.EnsureOwnedBy(userId);
        act.Should().NotThrow();
    }

    [Fact]
    public void EnsureOwnedBy_WithWrongUserId_ThrowsUnauthorizedTaskAccessException()
    {
        var task = TaskItem.Create("T", null, TaskPriority.Low, null, Guid.NewGuid());
        var act = () => task.EnsureOwnedBy(Guid.NewGuid());
        act.Should().Throw<UnauthorizedTaskAccessException>();
    }

    [Fact]
    public void Create_SetsCreatedAtAndUpdatedAtToUtcNow()
    {
        var before = DateTime.UtcNow.AddSeconds(-1);
        var task = MakeTask();
        task.CreatedAt.Should().BeAfter(before);
        task.UpdatedAt.Should().BeAfter(before);
    }

    [Fact]
    public void Update_ChangesUpdatedAt()
    {
        var task = MakeTask();
        var created = task.UpdatedAt;
        System.Threading.Thread.Sleep(10);
        task.Update("New", null, TaskPriority.Low, null);
        task.UpdatedAt.Should().BeAfter(created);
    }
}
