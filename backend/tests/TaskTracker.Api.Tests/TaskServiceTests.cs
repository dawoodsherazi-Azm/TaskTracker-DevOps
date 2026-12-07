using TaskTracker.Api.Services;

namespace TaskTracker.Api.Tests;

public class TaskServiceTests
{
    [Fact]
    public void Add_TrimsTitle_AndAssignsIncrementingIds()
    {
        var svc = new TaskService();

        var first = svc.Add("  write tests  ");
        var second = svc.Add("ship it");

        Assert.Equal("write tests", first.Title);
        Assert.Equal(1, first.Id);
        Assert.Equal(2, second.Id);
        Assert.Equal(2, svc.GetAll().Count);
    }

    [Fact]
    public void Toggle_FlipsIsDone_AndReturnsNullForUnknownId()
    {
        var svc = new TaskService();
        var task = svc.Add("a");

        Assert.True(svc.Toggle(task.Id)!.IsDone);
        Assert.False(svc.Toggle(task.Id)!.IsDone);
        Assert.Null(svc.Toggle(999));
    }
}
