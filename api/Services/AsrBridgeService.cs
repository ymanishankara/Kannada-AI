using KannadaAI.Api.Models;
using System.Diagnostics;

namespace KannadaAI.Api.Services;

/// <summary>
/// Bridge that calls the Python ASR script via Process.Start.
/// This pattern lets you keep Python ML code completely separate —
/// you don't need to know Python to use or maintain this class.
/// 
/// The Python script (asr/infer.py) is called with:
///   python asr/infer.py --audio <path> --dialect <id>
/// and it writes JSON to stdout.
/// </summary>
public class AsrBridgeService(IConfiguration config, ILogger<AsrBridgeService> logger)
{
    private readonly string _pythonPath   = config["Python:ExecutablePath"] ?? "python";
    private readonly string _repoRoot     = config["Python:RepoRoot"]       ?? "../../../../";

    public async Task<TranscriptionResponse> TranscribeAsync(
        string audioFilePath,
        string? dialectId,
        string recordingId,
        CancellationToken ct = default)
    {
        var scriptPath = Path.Combine(_repoRoot, "asr", "infer.py");
        var args = $"\"{scriptPath}\" --audio \"{audioFilePath}\" --dialect \"{dialectId ?? "auto"}\" --format json";

        logger.LogInformation("Calling ASR: python {Script} {Args}", scriptPath, args);

        var psi = new ProcessStartInfo
        {
            FileName  = _pythonPath,
            Arguments = args,
            RedirectStandardOutput = true,
            RedirectStandardError  = true,
            UseShellExecute = false,
            CreateNoWindow  = true,
        };

        try
        {
            using var proc = Process.Start(psi)!;
            var stdout = await proc.StandardOutput.ReadToEndAsync(ct);
            var stderr = await proc.StandardError.ReadToEndAsync(ct);
            await proc.WaitForExitAsync(ct);

            if (proc.ExitCode != 0)
            {
                logger.LogError("ASR script error: {Stderr}", stderr);
                throw new InvalidOperationException("ASR processing failed: " + stderr);
            }

            // Parse stdout JSON: {"transcript":"...", "dialect":"...", "confidence":0.9, "duration":4.2}
            using var doc = System.Text.Json.JsonDocument.Parse(stdout);
            var root = doc.RootElement;
            return new TranscriptionResponse(
                RecordingId:     recordingId,
                Transcript:      root.GetProperty("transcript").GetString()  ?? "",
                DetectedDialect: root.GetProperty("dialect").GetString()     ?? dialectId ?? "unknown",
                ConfidenceScore: root.GetProperty("confidence").GetDouble(),
                DurationSeconds: root.GetProperty("duration").GetDouble()
            );
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to run ASR bridge");
            throw;
        }
    }
}
