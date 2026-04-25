using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Domain.Entities;
using TaskFlow.Infrastructure.Persistence;
using TaskFlow.Infrastructure.Persistence.Repositories;

namespace TaskFlow.Infrastructure.Tests.Repositories;

public class TaskRepositoryTests : IDisposable
{
    private readonly AppDbContext _db;
    private readonly TaskRepository _repo;
    private readonly Guid _userId = Guid.NewGuid();

    public TaskRepositoryTests()
    {
        var opts = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        _db = new AppDbContext(opts);
        _repo = new TaskRepository(_db);
    }

    public void Dispose() => _db.Dispose();

    private TaskItem MakeTask(string title = "Task", Guid? userId = null) =>
        TaskItem.Create(title, null, TaskPriority.Medium, null, userId ?? _userId);

    [Fact]
    public async Task AddAsync_ThenGetById_ReturnsTask()
    {
        //Arrange
        var task = MakeTask("Buy milk");

        //Act
        await _repo.AddAsync(task);
        var found = await _repo.GetByIdAsync(task.Id);

        //Assert
        found.Should().NotBeNull();
        found!.Title.Should().Be("Buy milk");
    }

    [Fact]
    public async Task GetByIdAsync_NonExistentId_ReturnsNull()
    {
        //Act
        var result = await _repo.GetByIdAsync(Guid.NewGuid());

        //Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetByUserIdAsync_ReturnsOnlyUsersTasks()
    {
        //Arrange
        var otherUser = Guid.NewGuid();
        await _repo.AddAsync(MakeTask("My task", _userId));
        await _repo.AddAsync(MakeTask("Their task", otherUser));

        //Act
        var result = await _repo.GetByUserIdAsync(_userId, null, null, null);

        //Assert
        result.Should().HaveCount(1);
        result[0].Title.Should().Be("My task");
    }

    [Fact]
    public async Task GetByUserIdAsync_WithSearchFilter_ReturnsMatchingTasks()
    {
        //Arrange
        await _repo.AddAsync(MakeTask("Buy milk"));
        await _repo.AddAsync(MakeTask("Buy bread"));
        await _repo.AddAsync(MakeTask("Exercise"));

        //Act
        var result = await _repo.GetByUserIdAsync(_userId, "Buy", null, null);

        //Assert
        result.Should().HaveCount(2);
        result.All(t => t.Title.Contains("Buy")).Should().BeTrue();
    }

    [Fact]
    public async Task GetByUserIdAsync_WithStatusFilter_ReturnsOnlyMatchingStatus()
    {
        //Arrange
        var task1 = MakeTask("Task 1");
        var task2 = MakeTask("Task 2");
        task2.Complete();
        await _repo.AddAsync(task1);
        await _repo.AddAsync(task2);

        //Act
        var result = await _repo.GetByUserIdAsync(_userId, null, TaskItemStatus.Completed, null);

        //Assert
        result.Should().HaveCount(1);
        result[0].Status.Should().Be(TaskItemStatus.Completed);
    }

    [Fact]
    public async Task UpdateAsync_PersistsChanges()
    {
        //Arrange
        var task = MakeTask("Original");
        await _repo.AddAsync(task);
        task.Update("Updated", null, TaskPriority.High, null);

        //Act
        await _repo.UpdateAsync(task);
        var found = await _repo.GetByIdAsync(task.Id);

        //Assert
        found!.Title.Should().Be("Updated");
        found.Priority.Should().Be(TaskPriority.High);
    }

    [Fact]
    public async Task DeleteAsync_RemovesTask()
    {
        //Arrange
        var task = MakeTask();
        await _repo.AddAsync(task);

        //Act
        await _repo.DeleteAsync(task);
        var found = await _repo.GetByIdAsync(task.Id);

        //Assert
        found.Should().BeNull();
    }
}
