using System.Collections.Concurrent;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();

var app = builder.Build();
app.UseExceptionHandler();
app.MapOpenApi();

var items = new ConcurrentDictionary<Guid, WorkItem>();

app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));

app.MapGet("/api/work-items", () =>
    Results.Ok(items.Values.OrderBy(x => x.CreatedAtUtc)));

app.MapGet("/api/work-items/{id:guid}", (Guid id) =>
    items.TryGetValue(id, out var item) ? Results.Ok(item) : Results.NotFound());

app.MapPost("/api/work-items", (CreateWorkItemRequest request) =>
{
    var title = request.Title?.Trim();
    if (string.IsNullOrWhiteSpace(title) || title.Length > 160)
        return Results.ValidationProblem(new Dictionary<string, string[]>
        {
            ["title"] = ["Title is required and must be 160 characters or fewer."]
        });

    var item = new WorkItem(Guid.NewGuid(), title, DateTimeOffset.UtcNow, false);
    items[item.Id] = item;
    return Results.Created($"/api/work-items/{item.Id}", item);
});

app.MapPatch("/api/work-items/{id:guid}/complete", (Guid id) =>
{
    if (!items.TryGetValue(id, out var existing)) return Results.NotFound();
    var updated = existing with { IsCompleted = true };
    items[id] = updated;
    return Results.Ok(updated);
});

app.Run();

public sealed record WorkItem(Guid Id, string Title, DateTimeOffset CreatedAtUtc, bool IsCompleted);
public sealed record CreateWorkItemRequest(string? Title);
