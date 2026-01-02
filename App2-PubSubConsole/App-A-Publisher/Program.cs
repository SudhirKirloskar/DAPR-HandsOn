using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;

Console.WriteLine("[Publisher] AppA-Publisher starting...");

var daprHttpPort = 3500; // Sidecar port for publisher
var pubsubName = "pubsub";
var topicName = "orders";

var baseUrl = $"http://localhost:{daprHttpPort}/v1.0/publish/{pubsubName}/{topicName}";
using var http = new HttpClient();

// Example event payload
var evt = new
{
    orderId = 101,
    product = "Laptop",
    amount = 74999,
    currency = "INR"
};

Console.WriteLine($"[Publisher] Publishing to {baseUrl}");
var response = await http.PostAsJsonAsync(baseUrl, evt);

Console.WriteLine($"[Publisher] Status: {(int)response.StatusCode} {response.StatusCode}");
var body = await response.Content.ReadAsStringAsync();
if (!string.IsNullOrWhiteSpace(body))
{
    Console.WriteLine($"[Publisher] Response body: {body}");
}

Console.WriteLine("[Publisher] Done.");
