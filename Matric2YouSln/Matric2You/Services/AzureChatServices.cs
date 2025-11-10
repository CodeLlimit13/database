using Newtonsoft.Json;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace YourApp.Services
{
    public class AzureChatService
    {
        private readonly HttpClient _httpClient;
        private readonly string _endpoint;
        private readonly string _apiKey;

        public AzureChatService(string endpoint, string apiKey)
        {
            _endpoint = endpoint;
            _apiKey = apiKey;
            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
        }

        public async Task<string> SendMessageAsync(string userMessage)
        {
            // Build the payload
            var payload = new
            {
                messages = new[]
                {
                    new { role = "system", content = "You are an AI assistant that helps people find information." },
                    new { role = "user", content = userMessage }
                },
                max_tokens = 800 // Adjust based on your needs
            };

            var response = await _httpClient.PostAsJsonAsync(_endpoint, payload);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadAsStringAsync();

            // Deserialize JSON into our schema
            var chatResponse = JsonConvert.DeserializeObject<ChatResponse>(result);

            // Return the assistant's content
            return chatResponse?.choices?[0]?.message?.content ?? "No response from AI.";
        }
    }

    // JSON schema classes
    public class ChatResponse
    {
        public Choice[]? choices { get; set; }
    }

    public class Choice
    {
        public Message? message { get; set; }
        public string? finish_reason { get; set; }
    }

    public class Message
    {
        public string? role { get; set; }
        public string? content { get; set; }
    }
}