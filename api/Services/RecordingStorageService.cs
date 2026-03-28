using KannadaAI.Api.Models;

namespace KannadaAI.Api.Services;

/// <summary>
/// Handles saving uploaded voice recordings to disk and tracking metadata.
/// In production: replace with Azure Blob Storage or AWS S3.
/// </summary>
public class RecordingStorageService(IConfiguration config, ILogger<RecordingStorageService> logger)
{
    private readonly string _storagePath = config["Storage:RecordingsPath"] ?? "recordings";

    public async Task<RecordingMetadata> SaveAsync(
        IFormFile file,
        string dialectId,
        string promptKannada,
        CancellationToken ct = default)
    {
        Directory.CreateDirectory(_storagePath);

        var id       = Guid.NewGuid().ToString("N");
        var ext      = Path.GetExtension(file.FileName).ToLower();
        var fileName = $"{dialectId}_{id}{ext}";
        var filePath = Path.Combine(_storagePath, fileName);

        await using var stream = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(stream, ct);

        var meta = new RecordingMetadata(
            Id:            id,
            DialectId:     dialectId,
            PromptKannada: promptKannada,
            FilePath:      filePath,
            RecordedAt:    DateTime.UtcNow,
            FileSizeBytes: file.Length,
            Transcript:    null,
            IsValidated:   false
        );

        logger.LogInformation("Saved recording {Id} for dialect {Dialect} ({Bytes} bytes)",
            id, dialectId, file.Length);

        return meta;
    }

    public string? GetFilePath(string recordingId, string dialectId)
    {
        // Simple scan — replace with DB lookup in production
        var pattern = $"{dialectId}_{recordingId}*";
        return Directory.GetFiles(_storagePath, pattern).FirstOrDefault();
    }
}
