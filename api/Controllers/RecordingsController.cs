using Microsoft.AspNetCore.Mvc;
using KannadaAI.Api.Models;
using KannadaAI.Api.Services;

namespace KannadaAI.Api.Controllers;

/// <summary>
/// Handles community voice data collection.
/// POST /api/recordings/upload   — upload a voice recording
/// POST /api/recordings/transcribe/{id} — run ASR on a recording
/// GET  /api/recordings/stats    — submission statistics
/// </summary>
[ApiController]
[Route("api/recordings")]
public class RecordingsController(
    RecordingStorageService storage,
    AsrBridgeService asr,
    DialectService dialects,
    ILogger<RecordingsController> logger) : ControllerBase
{
    private static long _totalRecordings;   // In-memory counter; use DB in production

    /// <summary>
    /// Upload a voice recording from the community data collection UI.
    /// Accepts WebM/WAV/MP3 audio files.
    /// </summary>
    [HttpPost("upload")]
    [RequestSizeLimit(50 * 1024 * 1024)]   // 50 MB max
    [ProducesResponseType(typeof(RecordingUploadResponse), 200)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> Upload(
        IFormFile audio,
        [FromForm] string dialectId,
        [FromForm] string promptKannada,
        CancellationToken ct)
    {
        if (audio is null || audio.Length == 0)
            return BadRequest("No audio file provided.");

        if (!dialects.IsValid(dialectId))
            return BadRequest($"Unknown dialect '{dialectId}'. Call GET /api/dialects for valid options.");

        var allowed = new[] { ".webm", ".wav", ".mp3", ".ogg", ".m4a" };
        var ext = Path.GetExtension(audio.FileName).ToLower();
        if (!allowed.Contains(ext))
            return BadRequest($"Audio format '{ext}' not supported. Use: {string.Join(", ", allowed)}");

        var meta = await storage.SaveAsync(audio, dialectId, promptKannada, ct);
        Interlocked.Increment(ref _totalRecordings);

        logger.LogInformation("Recording uploaded: {Id}", meta.Id);

        return Ok(new RecordingUploadResponse(
            RecordingId:   meta.Id,
            DialectId:     meta.DialectId,
            PromptKannada: meta.PromptKannada,
            FileSizeBytes: meta.FileSizeBytes,
            Message:       "ಧನ್ಯವಾದ! Your contribution helps build KannadaAI."
        ));
    }

    /// <summary>
    /// Run ASR (speech-to-text) on a previously uploaded recording.
    /// Calls the Python asr/infer.py script under the hood.
    /// </summary>
    [HttpPost("transcribe/{recordingId}")]
    [ProducesResponseType(typeof(TranscriptionResponse), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Transcribe(
        string recordingId,
        [FromQuery] string dialectId,
        CancellationToken ct)
    {
        var filePath = storage.GetFilePath(recordingId, dialectId);
        if (filePath is null)
            return NotFound($"Recording '{recordingId}' not found.");

        var result = await asr.TranscribeAsync(filePath, dialectId, recordingId, ct);
        return Ok(result);
    }

    /// <summary>Returns aggregate contribution statistics.</summary>
    [HttpGet("stats")]
    [ProducesResponseType(200)]
    public IActionResult Stats() =>
        Ok(new
        {
            totalRecordings    = _totalRecordings,
            dialectsSupported  = dialects.GetAll().Count,
            message            = "ಕನ್ನಡ AI ನಿರ್ಮಾಣಕ್ಕೆ ಸಹಾಯ ಮಾಡಿದ್ದಕ್ಕೆ ಧನ್ಯವಾದ!"
        });
}
