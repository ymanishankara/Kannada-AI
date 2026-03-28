using KannadaAI.Api.Models;
using System.Diagnostics;
using System.Text.Json;

namespace KannadaAI.Api.Services;

/// <summary>
/// Bridge that calls the Python TTS script via Process.Start.
/// Converts Kannada text to speech audio, returns a URL to the audio file.
/// </summary>
public class TtsBridgeService(IConfiguration config, ILogger<TtsBridgeService> logger, IWebHostEnvironment env)
{
    private readonly string _pythonPath  = config["Python:ExecutablePath"] ?? "python";
    private readonly string _repoRoot    = config["Python:RepoRoot"]       ?? "../../../../";
    private readonly string _audioOutDir = "audio_out";

    public async Task<TtsResponse> SynthesizeAsync(
        string text,
        string dialectId,
        CancellationToken ct = default)
    {
        // Ensure output directory exists under wwwroot so audio is servable
        var wwwroot = env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
        var audioDir = Path.Combine(wwwroot, _audioOutDir);
        Directory.CreateDirectory(audioDir);

        var fileName   = $"tts_{Guid.NewGuid():N}.wav";
        var outputPath = Path.Combine(audioDir, fileName);
        var scriptPath = Path.Combine(_repoRoot, "tts", "infer.py");

        var args = $"\"{scriptPath}\" --text \"{text.Replace("\"", "'")}\" --dialect \"{dialectId}\" --output \"{outputPath}\"";

        var psi = new ProcessStartInfo
        {
            FileName               = _pythonPath,
            Arguments              = args,
            RedirectStandardOutput = true,
            RedirectStandardError  = true,
            UseShellExecute        = false,
            CreateNoWindow         = true,
        };

        logger.LogInformation("Calling TTS for dialect {Dialect}", dialectId);

        try
        {
            using var proc = Process.Start(psi)!;
            var stdout = await proc.StandardOutput.ReadToEndAsync(ct);
            await proc.WaitForExitAsync(ct);

            if (proc.ExitCode != 0)
            {
                var stderr = await proc.StandardError.ReadToEndAsync(ct);
                logger.LogError("TTS script error: {Stderr}", stderr);
                throw new InvalidOperationException("TTS synthesis failed.");
            }

            using var doc = JsonDocument.Parse(stdout);
            var duration = doc.RootElement.GetProperty("duration").GetDouble();
            var audioUrl = $"/audio_out/{fileName}";

            return new TtsResponse(audioUrl, dialectId, duration);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "TTS bridge failed");
            throw;
        }
    }
}
