namespace FileRecall.Core.Entities;

/// <summary>
/// Represents a single folder scan performed by FileRecall.
/// Used to track scan results, errors, and basic indexing history.
/// </summary>
public class ScanHistory
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public DateTime StartedAt { get; set; }

    public DateTime FinishedAt { get; set; }

    public string ScannedPath { get; set; } = string.Empty;

    public int FilesFound { get; set; }

    public int FilesChanged { get; set; }

    public bool Succeeded { get; set; }

    public string? ErrorMessage { get; set; }
}