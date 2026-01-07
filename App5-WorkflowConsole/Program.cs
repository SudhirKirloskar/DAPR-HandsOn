using Dapr.Client;
using Dapr.Workflow;

var builder = WebApplication.CreateBuilder(args);

// Register Dapr Workflow runtime and activities
builder.Services.AddDaprWorkflow(options =>
{
    options.RegisterWorkflow<OrderWorkflow>();
    options.RegisterActivity<ValidateOrderActivity>();
    options.RegisterActivity<ProcessPaymentActivity>();
    options.RegisterActivity<SaveResultActivity>();
});

// Add Dapr client for state operations
builder.Services.AddSingleton<DaprClient>(_ => new DaprClientBuilder().Build());

var app = builder.Build();

// Endpoint to start workflow
app.MapPost("/start-order", async (DaprWorkflowClient client) =>
{
    var instanceId = Guid.NewGuid().ToString();
    await client.ScheduleNewWorkflowAsync(
        nameof(OrderWorkflow),
        instanceId,
        new OrderData { OrderId = 101, Amount = 5000 }
    );
    Console.WriteLine($"[APP5]...........Workflow scheduled with ID = {instanceId}");
    return Results.Ok($"Workflow scheduled with ID = {instanceId}");
});

// Endpoint to check workflow status (reads from state store)
app.MapGet("/status/{instanceId}", async (string instanceId, DaprClient dapr) =>
{
    var key = $"workflow:{instanceId}:result";
    var result = await dapr.GetStateAsync<string>("statestore", key);

    if (result is null)
    {
        Console.WriteLine($"[APP5]...........No result found yet for {instanceId}");
        return Results.Ok(new
        {
            InstanceId = instanceId,
            RuntimeStatus = "RunningOrUnknown",
            Output = (string?)null
        });
    }

    Console.WriteLine($"[APP5]...........Queried result for {instanceId}: {result}");
    return Results.Ok(new
    {
        InstanceId = instanceId,
        RuntimeStatus = "Completed",
        Output = result
    });
});

app.Run("http://localhost:5300");

// ------------------- Workflow definition -------------------

public class OrderWorkflow : Workflow<OrderData, string>
{
    public override async Task<string> RunAsync(WorkflowContext context, OrderData input)
    {
        await context.CallActivityAsync(nameof(ValidateOrderActivity), input);
        var result = await context.CallActivityAsync<string>(nameof(ProcessPaymentActivity), input);

        // Save result to state
        await context.CallActivityAsync(nameof(SaveResultActivity), new SaveResultInput
        {
            InstanceId = context.InstanceId,
            Result = result
        });

        Console.WriteLine($"[APP5]...........Workflow completed with result: {result}");
        return result;
    }
}

// ------------------- Activities -------------------

public class ValidateOrderActivity : WorkflowActivity<OrderData, object>
{
    public override Task<object> RunAsync(WorkflowActivityContext context, OrderData input)
    {
        Console.WriteLine($"[APP5]...........Validating order {input.OrderId}...");
        return Task.FromResult<object>(true);
    }
}

public class ProcessPaymentActivity : WorkflowActivity<OrderData, string>
{
    public override Task<string> RunAsync(WorkflowActivityContext context, OrderData input)
    {
        Console.WriteLine($"[APP5]...........Processing payment of {input.Amount}...");
        return Task.FromResult("Payment successful");
    }
}

public class SaveResultActivity : WorkflowActivity<SaveResultInput, object>
{
    private readonly DaprClient _dapr;
    public SaveResultActivity(DaprClient dapr) => _dapr = dapr;

    public override async Task<object> RunAsync(WorkflowActivityContext context, SaveResultInput input)
    {
        var key = $"workflow:{input.InstanceId}:result";
        await _dapr.SaveStateAsync("statestore", key, input.Result);
        Console.WriteLine($"[APP5]...........Saved result to state with key: {key}");
        return true;
    }
}

// ------------------- Data models -------------------

public record OrderData
{
    public int OrderId { get; init; }
    public int Amount { get; init; }
}

public record SaveResultInput
{
    public string InstanceId { get; init; } = default!;
    public string Result { get; init; } = default!;
}
