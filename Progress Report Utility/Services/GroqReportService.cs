using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using EdTechAnalytics.Api.DTOs;

namespace EdTechAnalytics.Api.Services
{
    public class GroqReportService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private readonly string _model;

        public GroqReportService(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _apiKey = config["GroqConfig:ApiKey"];
            _model = config["GroqConfig:Model"];
        }

        public async Task<string> GenerateExecutiveSummaryAsync(ClassPerformanceDTO classData)
        {
            // 1. Convert our beautiful math back into a JSON string for the AI to read
            string dataPacket = JsonSerializer.Serialize(classData);

            // 2. Define the strict System Prompt
            var payload = new
            {
                model = _model,
                messages = new[]
                {
                    new { role = "system", content = "You are a Senior Academic Auditor. Analyze the provided JSON class data. Output a highly professional, zero-fluff report with two sections: 'Observed Trends' (bullet points) and 'Strategic Interventions' (bullet points). Do not use introductory or concluding conversational text." },
                    new { role = "user", content = dataPacket }
                },
                temperature = 0.2 // Low temperature for highly analytical, consistent text
            };

            // 3. Build the request
            var request = new HttpRequestMessage(HttpMethod.Post, "https://api.groq.com/openai/v1/chat/completions");
            request.Headers.Add("Authorization", $"Bearer {_apiKey}");
            request.Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

            // 4. Send to Groq and parse the response
            var response = await _httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();

            var responseBody = await response.Content.ReadAsStringAsync();
            using var document = JsonDocument.Parse(responseBody);

            // Extract the actual AI text from the Groq JSON response
            return document.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString();
        }
    }
}