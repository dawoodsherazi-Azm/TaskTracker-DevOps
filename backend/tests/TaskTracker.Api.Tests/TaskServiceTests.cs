using Microsoft.EntityFrameworkCore;
using TaskTracker.Api.Data;
using TaskTracker.Api.Services;

namespace TaskTracker.Api.Tests;

public class TaskServiceTests
{
    private static TaskService CreateService()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new TaskService(new AppDbContext(options));
    }

    [Fact]
    public void Add_TrimsTitle_AndAssignsIncrementingIds()
    {
        var svc = CreateService();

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
        var svc = CreateService();
        var task = svc.Add("a");

        Assert.True(svc.Toggle(task.Id)!.IsDone);
        Assert.False(svc.Toggle(task.Id)!.IsDone);
        Assert.Null(svc.Toggle(999));
    }

    [Fact]
    public void Update_ChangesTitle_AndReturnsNullForUnknownId()
    {
        var svc = CreateService();
        var task = svc.Add("old");

        Assert.Equal("new", svc.Update(task.Id, " new ")!.Title);
        Assert.Null(svc.Update(999, "x"));
    }
}
