using Bunit;
using FluentAssertions;
using MudBlazor.Services;
using TaskFlow.Application.DTOs;
using TaskFlow.Client.Components;

namespace TaskFlow.Client.Tests.Components;

public sealed class TaskCardTests : IAsyncLifetime
{
    private BunitContext _ctx = null!;

    public Task InitializeAsync()
    {
        _ctx = new BunitContext();
        _ctx.Services.AddMudServices();
        _ctx.JSInterop.Mode = JSRuntimeMode.Loose;
        return Task.CompletedTask;
    }

    public Task DisposeAsync()
    {
        try { _ctx.Dispose(); } catch (InvalidOperationException) { }
        return Task.CompletedTask;
    }

    private static TaskDto MakeDto(string title = "Test Task", string status = "Pending", string priority = "Medium") =>
        new(Guid.NewGuid(), title, "Description", status, priority, null, DateTime.UtcNow, DateTime.UtcNow, Guid.NewGuid());

    [Fact]
    public void TaskCard_RendersTitle()
    {
        //Arrange
        var task = MakeDto("Buy groceries");

        //Act
        var cut = _ctx.Render<TaskCard>(p => p.Add(c => c.Task, task));

        //Assert
        cut.Markup.Should().Contain("Buy groceries");
    }

    [Fact]
    public void TaskCard_RendersStatusChip()
    {
        //Arrange
        var task = MakeDto(status: "Completed");

        //Act
        var cut = _ctx.Render<TaskCard>(p => p.Add(c => c.Task, task));

        //Assert
        cut.Markup.Should().Contain("Completed");
    }

    [Fact]
    public void TaskCard_HighPriority_RendersHighLabel()
    {
        //Arrange
        var task = MakeDto(priority: "High");

        //Act
        var cut = _ctx.Render<TaskCard>(p => p.Add(c => c.Task, task));

        //Assert
        cut.Markup.Should().Contain("High");
    }

    [Fact]
    public void TaskCard_WhenCompleted_DoesNotShowCompleteButton()
    {
        //Arrange
        var task = MakeDto(status: "Completed");

        //Act
        var cut = _ctx.Render<TaskCard>(p => p.Add(c => c.Task, task));
        var buttons = cut.FindAll("button");

        //Assert
        // Edit and Delete should still be present (2 buttons); Complete button hidden
        buttons.Count.Should().Be(2);
    }

    [Fact]
    public void TaskCard_WhenPending_ShowsCompleteButton()
    {
        //Arrange
        var task = MakeDto(status: "Pending");

        //Act
        var cut = _ctx.Render<TaskCard>(p => p.Add(c => c.Task, task));
        var buttons = cut.FindAll("button");

        //Assert
        // Edit + Complete + Delete = 3 buttons
        buttons.Count.Should().Be(3);
    }
}
