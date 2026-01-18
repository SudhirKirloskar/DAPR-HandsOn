using System;
using System.Net.Http;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("Milestone 6 Demo: Secrets + Observability");

        using var client = new HttpClient();
        var response = await client.GetAsync("http://localhost:3501/v1.0/secrets/local-secret-store/mysql-password");
        var secretJson = await response.Content.ReadAsStringAsync();

        Console.WriteLine("Retrieved secret from Dapr:");
        Console.WriteLine(secretJson);

        Console.WriteLine("Simulating a dummy workflow step...");
        await Task.Delay(500);
        Console.WriteLine("Simultion of Dummy Workflow step completed.");
    }
}
