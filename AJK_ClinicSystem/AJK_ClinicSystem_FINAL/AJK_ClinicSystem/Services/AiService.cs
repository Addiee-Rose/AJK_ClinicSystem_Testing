using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace AJK_ClinicSystem.Services
{
    // Talks to an AI service. It works with two kinds of providers:
    //   - "Groq" (and other OpenAI-style services such as Gemini or OpenRouter)
    //   - "Claude" (Anthropic)
    // Which one is used is chosen by "Ai:Provider" in appsettings.json.
    //
    // If the AI is not set up, or anything goes wrong (no internet, wrong key, free limit reached),
    // AskAsync returns null and the rest of the website keeps working normally.
    public class AiService
    {
        private readonly HttpClient _http;
        private readonly string _model;
        private readonly bool _isClaude;
        private readonly bool _enabled;

        public AiService(HttpClient http, IConfiguration config)
        {
            _http = http;

            // Which provider is active? (for example "Groq" or "Claude")
            string provider = config["Ai:Provider"] ?? "";
            _isClaude = provider.Equals("Claude", StringComparison.OrdinalIgnoreCase);

            // Read that provider's settings: Ai:<Provider>:BaseUrl / ApiKey / Model
            string baseUrl = config["Ai:" + provider + ":BaseUrl"] ?? "";
            string apiKey = config["Ai:" + provider + ":ApiKey"] ?? "";
            string apiVersion = config["Ai:" + provider + ":ApiVersion"] ?? "2023-06-01";
            _model = config["Ai:" + provider + ":Model"] ?? "";

            _enabled = provider != "" && baseUrl != "" && apiKey != "" && _model != "";
            if (!_enabled) return;

            _http.BaseAddress = new Uri(baseUrl);
            _http.Timeout = TimeSpan.FromSeconds(20);

            if (_isClaude)
            {
                // Claude uses its own two headers
                _http.DefaultRequestHeaders.Add("x-api-key", apiKey);
                _http.DefaultRequestHeaders.Add("anthropic-version", apiVersion);
            }
            else
            {
                // Groq and other OpenAI-style services use a "Bearer" key
                _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
            }
        }

        // systemInstruction = the rules for the AI, userText = the text it should work on.
        // Returns the AI's answer, or null if the AI could not answer.
        public async Task<string?> AskAsync(string systemInstruction, string userText)
        {
            if (!_enabled) return null;

            try
            {
                string path;
                string json;

                if (_isClaude)
                {
                    // Claude's "Messages" format: the rules go in a top-level "system" field
                    path = "messages";
                    json = JsonSerializer.Serialize(new
                    {
                        model = _model,
                        max_tokens = 300,
                        system = systemInstruction,
                        messages = new[]
                        {
                            new { role = "user", content = userText }
                        }
                    });
                }
                else
                {
                    // OpenAI-style "chat completions" format: the rules are a message with role "system"
                    path = "chat/completions";
                    json = JsonSerializer.Serialize(new
                    {
                        model = _model,
                        temperature = 0.2,
                        messages = new[]
                        {
                            new { role = "system", content = systemInstruction },
                            new { role = "user", content = userText }
                        }
                    });
                }

                var content = new StringContent(json, Encoding.UTF8, "application/json");
                HttpResponseMessage response = await _http.PostAsync(path, content);

                if (!response.IsSuccessStatusCode) return null;

                string responseText = await response.Content.ReadAsStringAsync();
                using JsonDocument doc = JsonDocument.Parse(responseText);
                JsonElement root = doc.RootElement;

                if (_isClaude)
                {
                    // Claude answers with: { "content": [ { "text": "..." } ] }
                    return root.GetProperty("content")[0].GetProperty("text").GetString();
                }

                // OpenAI-style answers with: { "choices": [ { "message": { "content": "..." } } ] }
                return root.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString();
            }
            catch
            {
                return null;   // network problem, timeout, bad key, unexpected answer, etc.
            }
        }
    }
}
