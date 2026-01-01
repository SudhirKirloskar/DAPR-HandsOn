var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "AppB is running");
app.MapGet("/sayhello", () => "Hello from AppB via Dapr!");

app.Run();
