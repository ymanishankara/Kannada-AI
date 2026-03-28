using KannadaAI.Api.Models;
using System.Text;
using System.Text.Json;

namespace KannadaAI.Api.Services;

/// <summary>
/// Talks to a locally running Ollama instance.
/// Ollama exposes a REST API at http://localhost:11434 — no Python needed.
/// 
/// To run Ollama with a Kannada-capable model:
///   ollama pull llama3
///   ollama run llama3
/// 
/// Later you can replace "llama3" with a fine-tuned KannadaAI model once
/// you upload it to Ollama / HuggingFace.
/// </summary>
public class OllamaService(HttpClient httpClient, IConfiguration config, ILogger<OllamaService> logger)
{
    private readonly string _baseUrl    = config["Ollama:BaseUrl"]  ?? "http://localhost:11434";
    private readonly string _modelName  = config["Ollama:Model"]    ?? "llama3";

    private const string SystemPrompt =
        "You are KannadaAI, a helpful assistant that speaks Kannada fluently. " +
        "Always respond in Kannada unless the user writes in English. " +
        "Be culturally aware of Karnataka's diverse regional dialects. " +
        "Match the dialect style of the user when possible.";

    /// <summary>
    /// Sends a message to the Ollama LLM and returns the assistant's reply.
    /// </summary>
    public async Task<(string Reply, double LatencyMs)> ChatAsync(
        string userMessage,
        string dialectId,
        CancellationToken ct = default)
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();

        var dialectHint = GetDialectSystemHint(dialectId);

        var payload = new
        {
            model = _modelName,
            stream = false,
            messages = new[]
            {
                new { role = "system",    content = SystemPrompt + "\n" + dialectHint },
                new { role = "user",      content = userMessage }
            }
        };

        var json = JsonSerializer.Serialize(payload);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        try
        {
            var response = await httpClient.PostAsync($"{_baseUrl}/api/chat", content, ct);
            response.EnsureSuccessStatusCode();
            var responseBody = await response.Content.ReadAsStringAsync(ct);
            using var doc = JsonDocument.Parse(responseBody);
            var reply = doc.RootElement
                .GetProperty("message")
                .GetProperty("content")
                .GetString() ?? "ಕ್ಷಮಿಸಿ, ಉತ್ತರ ದೊರೆಯಲಿಲ್ಲ.";

            sw.Stop();
            return (reply, sw.Elapsed.TotalMilliseconds);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ollama call failed for model {Model}", _modelName);
            sw.Stop();
            return ("ಕ್ಷಮಿಸಿ, ತಾಂತ್ರಿಕ ತೊಂದರೆ ಆಗಿದೆ. ದಯವಿಟ್ಟು ಮತ್ತೆ ಪ್ರಯತ್ನಿಸಿ.", sw.Elapsed.TotalMilliseconds);
        }
    }

    private static string GetDialectSystemHint(string dialectId) => dialectId switch
    {
        "north_karnataka"   => "The user speaks North Karnataka dialect (Dharwad/Hubli region). Use informal tone, Urdu-influenced vocabulary where natural.",
        "coastal_karnataka" => "The user speaks Coastal Karnataka dialect (Mangaluru/Udupi). Tulu influence is natural.",
        "bengaluru_urban"   => "The user speaks Bengaluru urban Kannada with English code-switching. Respond naturally with occasional English words.",
        "kodava"            => "The user speaks Kodava-influenced Kannada from Coorg region.",
        _                   => "The user speaks standard Mysuru-region Kannada."
    };
}
