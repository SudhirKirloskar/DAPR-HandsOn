using System;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "AppB is running");
app.MapGet("/sayhello", () => "Hello from AppB via Dapr!");

// Save state: POST /state/{key}
app.MapPost("/state/{key}", async (string key, HttpRequest request) =>
{
    using var reader = new StreamReader(request.Body, Encoding.UTF8);
    var raw = await reader.ReadToEndAsync();
    Console.WriteLine($"[DEBUG] Incoming raw payload for key={key}: {raw}");

    object? obj;
    try
    {
        obj = JsonSerializer.Deserialize<object?>(raw);
        if (obj == null)
        {
            Console.WriteLine("[ERROR] Deserialized payload is null");
            return Results.Problem("Invalid or empty JSON payload");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[ERROR] Failed to deserialize incoming payload: {ex.Message}");
        return Results.Problem($"Invalid JSON payload: {ex.Message}");
    }

    using var dapr = new HttpClient();
    var payload = JsonSerializer.Serialize(new[] { new { key = key, value = obj } });
    var content = new StringContent(payload, Encoding.UTF8, "application/json");

    var resp = await dapr.PostAsync("http://localhost:3500/v1.0/state/statestore", content);

    if (!resp.IsSuccessStatusCode)
    {
        var error = await resp.Content.ReadAsStringAsync();
        Console.WriteLine($"[ERROR] Dapr state API returned {(int)resp.StatusCode}: {error}");
        return Results.Problem($"Failed to save state: {(int)resp.StatusCode} - {error}");
    }

    Console.WriteLine($"[INFO] Saved key={key} successfully.");
    return Results.Ok($"Saved key={key}");
});

// Get state: GET /state/{key}
app.MapGet("/state/{key}", async (string key) =>
{
    using var dapr = new HttpClient();
    var resp = await dapr.GetAsync($"http://localhost:3500/v1.0/state/statestore/{Uri.EscapeDataString(key)}");
    if (resp.StatusCode == System.Net.HttpStatusCode.NotFound)
        return Results.NotFound($"Key {key} not found");

    if (!resp.IsSuccessStatusCode)
    {
        var error = await resp.Content.ReadAsStringAsync();
        Console.WriteLine($"[ERROR] Dapr state GET returned {(int)resp.StatusCode}: {error}");
        return Results.Problem($"Failed to get state: {(int)resp.StatusCode} - {error}");
    }

    var value = await resp.Content.ReadAsStringAsync();
    return Results.Text(value, "application/json");
});

// Delete state: DELETE /state/{key}
app.MapDelete("/state/{key}", async (string key) =>
{
    using var dapr = new HttpClient();
    var resp = await dapr.DeleteAsync($"http://localhost:3500/v1.0/state/statestore/{Uri.EscapeDataString(key)}");
    if (!resp.IsSuccessStatusCode)
    {
        var error = await resp.Content.ReadAsStringAsync();
        Console.WriteLine($"[ERROR] Dapr state DELETE returned {(int)resp.StatusCode}: {error}");
        return Results.StatusCode((int)resp.StatusCode);
    }

    Console.WriteLine($"[INFO] Deleted key={key} successfully.");
    return Results.Ok($"Deleted key={key}");
});

app.Run();
