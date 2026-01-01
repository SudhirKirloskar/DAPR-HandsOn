using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        var daprPort = "3501";
        using var client = new HttpClient();

        var key = "user:1001";
        var payload = "{\"name\":\"Sudhir\",\"role\":\"developer\"}";

        var baseUrl = $"http://localhost:{daprPort}/v1.0/invoke/AppB/method/state/{Uri.EscapeDataString(key)}";

        try
        {
            // Save
            var saveResp = await client.PostAsync(baseUrl, new StringContent(payload, Encoding.UTF8, "application/json"));
            Console.WriteLine("Save status: " + (int)saveResp.StatusCode);

            if (!saveResp.IsSuccessStatusCode)
            {
                var err = await saveResp.Content.ReadAsStringAsync();
                Console.WriteLine("Save error body: " + err);
                return;
            }

            // Get
            var getResponse = await client.GetAsync(baseUrl);
            Console.WriteLine("Get status: " + (int)getResponse.StatusCode);
            if (getResponse.IsSuccessStatusCode)
            {
                var getContent = await getResponse.Content.ReadAsStringAsync();
                Console.WriteLine("Retrieved: " + getContent);
            }
            else
            {
                var err = await getResponse.Content.ReadAsStringAsync();
                Console.WriteLine("Get error body: " + err);
            }

            // Delete
            var delResp = await client.DeleteAsync(baseUrl);
            Console.WriteLine("Delete status: " + (int)delResp.StatusCode);
            if (!delResp.IsSuccessStatusCode)
            {
                var err = await delResp.Content.ReadAsStringAsync();
                Console.WriteLine("Delete error body: " + err);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Unhandled exception: " + ex);
        }
    }
}
