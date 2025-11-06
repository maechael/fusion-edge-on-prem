using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.IO;

namespace BlazorDesktopApp.Services
{
    public class ExportService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;

        public ExportService(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _config = config;
        }

        public async Task<string?> ExportP6XerAsync(string accessToken, object payload)
        {
            var serverUrl = Environment.GetEnvironmentVariable("PRIMAVERA_API_URL")
                     ?? _config["PRIMAVERA_API_URL"];
            if (string.IsNullOrEmpty(serverUrl))
                throw new InvalidOperationException("Primavera BaseUrl is not configured.");

            var url = $"{serverUrl}/api/restapi/action/exportP6xer";

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(url, content);
            var responseBody = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Export failed ({response.StatusCode}): {responseBody}");
            }

            Console.WriteLine($"[DEBUG] Export response: {responseBody}");
            return responseBody;
        }
    }
}
