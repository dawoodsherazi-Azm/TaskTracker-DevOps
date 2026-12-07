using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace TaskTracker.Api.Tests;

public class TasksApiTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Health_ReturnsOk()
    {
        var res = await _client.GetAsync("/health");
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
    }

    [Fact]
    public async Task Post_EmptyTitle_ReturnsBadRequest()
    {
        var res = await _client.PostAsJsonAsync("/api/tasks", new { title = " " });
        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
    }

    [Fact]
    public async Task Post_ThenGet_ReturnsCreatedTask()
    {
        var created = await _client.PostAsJsonAsync("/api/tasks", new { title = "integration" });
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);

        var list = await _client.GetFromJsonAsync<List<TaskDto>>("/api/tasks");
        Assert.Contains(list!, t => t.Title == "integration");
    }

    private record TaskDto(int Id, string Title, bool IsDone);
}
