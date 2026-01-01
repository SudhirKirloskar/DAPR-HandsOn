using System.Net.Http;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        var httpClient = new HttpClient();

        // Dapr sidecar default port is 3500
        var url = "http://localhost:3500/v1.0/invoke/appb/method/sayhello";
        var response = await httpClient.GetStringAsync(url);

        Console.WriteLine("Response from AppB: " + response);
    }
}
