using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Health check endpoint
app.MapGet("/", () => "AppC-Subscriber is running");

// Subscription route for topic 'orders'
app.MapPost("/orders", async (HttpRequest request) =>
{
    using var reader = new StreamReader(request.Body);
    var body = await reader.ReadToEndAsync();

    Console.WriteLine($"[Subscriber] Received event on 'orders': {body}");

    // Optional: parse JSON payload
    try
    {
        using var doc = JsonDocument.Parse(body);
        var root = doc.RootElement;
        if (root.ValueKind == JsonValueKind.Object)
        {
            if (root.TryGetProperty("orderId", out var orderId))
                Console.WriteLine($"[Subscriber] orderId: {orderId}");
            if (root.TryGetProperty("product", out var product))
                Console.WriteLine($"[Subscriber] product: {product}");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[Subscriber] JSON parse error: {ex.Message}");
    }

    // Dapr expects 200 OK to confirm message processed
    return Results.Ok();
});

// Dapr subscription declaration
app.MapGet("/dapr/subscribe", () => new[]
{
    new {
        pubsubname = "pubsub",
        topic = "orders",
        route = "orders"
    }
});

// Force app to run on port 5001
app.Run("http://localhost:5001");
