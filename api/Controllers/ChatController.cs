using Microsoft.AspNetCore.Mvc;
using KannadaAI.Api.Models;
using KannadaAI.Api.Services;

namespace KannadaAI.Api.Controllers;

/// <summary>
/// Chat endpoint — user sends a text message, gets a Kannada LLM response.
/// GET  /api/dialects         — list all supported dialects
/// POST /api/chat             — send a message, get a Kannada reply
/// </summary>
[ApiController]
[Route("api")]
public class ChatController(
    OllamaService ollama,
    DialectService dialects,
    ILogger<ChatController> logger) : ControllerBase
{
    /// <summary>Returns all supported Kannada dialects.</summary>
    [HttpGet("dialects")]
    [ProducesResponseType(typeof(IReadOnlyList<Dialect>), 200)]
    public IActionResult GetDialects() => Ok(dialects.GetAll());

    /// <summary>
    /// Send a message to the Kannada AI assistant.
    /// The dialectId influences the LLM's tone and vocabulary.
    /// </summary>
    [HttpPost("chat")]
    [ProducesResponseType(typeof(ChatResponse), 200)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> Chat(
        [FromBody] ChatRequest request,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Message))
            return BadRequest("Message cannot be empty.");

        var dialectId  = dialects.IsValid(request.DialectId) ? request.DialectId! : "mysuru";
        var sessionId  = request.SessionId ?? Guid.NewGuid().ToString("N");

        logger.LogInformation("Chat | dialect={Dialect} | session={Session} | msg={Msg}",
            dialectId, sessionId, request.Message[..Math.Min(60, request.Message.Length)]);

        var (reply, latencyMs) = await ollama.ChatAsync(request.Message, dialectId, ct);

        return Ok(new ChatResponse(reply, dialectId, sessionId, latencyMs));
    }

    /// <summary>Health check.</summary>
    [HttpGet("health")]
    public IActionResult Health() => Ok(new { status = "ok", timestamp = DateTime.UtcNow });
}
