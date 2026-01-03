using Dapr.Client;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<DaprClient>(_ => new DaprClientBuilder().Build());

var app = builder.Build();

app.MapGet("/", () => "App4 Cron Binding Console: alive");

// Binding handler: Dapr will call this when cron fires
app.MapPost("/my-schedule", async (HttpContext ctx, DaprClient daprClient) =>
{
    var key = "cron-counter";

    // Get current value (default to 0 if not found)
    var (value, _) = await daprClient.GetStateAndETagAsync<int>("statestore", key);
    var newValue = value + 1;

    // Save updated value
    await daprClient.SaveStateAsync("statestore", key, newValue);

    // Print to console
    Console.WriteLine($"[Cron Trigger] Counter updated: {newValue}");

    await ctx.Response.WriteAsync($"Counter updated: {newValue}");
});

// Optional endpoint to check current counter manually
app.MapGet("/counter", async (DaprClient daprClient) =>
{
    var count = await daprClient.GetStateAsync<int>("statestore", "cron-counter");
    return Results.Ok(new { count });
});

app.Run();
