var builder = WebApplication.CreateBuilder(args);
builder.Services.AddProblemDetails();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();

var app = builder.Build();
app.UseExceptionHandler();
app.MapOpenApi();

var items = new List<WorkItem>
{
    new(1, "Review API architecture", false),
    new(2, "Add integration tests", true)
};

app.MapGet("/api/work-items", () => Results.Ok(items));
app.MapGet("/api/work-items/{id:int}", (int id) =>
    items.FirstOrDefault(x => x.Id == id) is { } item ? Results.Ok(item) : Results.NotFound());
app.MapPost("/api/work-items", (CreateWorkItem request) =>
{
    if (string.IsNullOrWhiteSpace(request.Title))
        return Results.ValidationProblem(new Dictionary<string, string[]> { ["title"] = ["Title is required."] });

    var item = new WorkItem(items.Count == 0 ? 1 : items.Max(x => x.Id) + 1, request.Title.Trim(), false);
    items.Add(item);
    return Results.Created($"/api/work-items/{item.Id}", item);
});

app.Run();

record WorkItem(int Id, string Title, bool IsComplete);
record CreateWorkItem(string Title);
