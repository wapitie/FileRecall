namespace FileRecall.Core.Entities;

/// <summary>
/// Represents a file discovered by FileRecall during a folder scan.
/// This stores metadata only, not the actual file content.
/// </summary>
public class IndexedFile
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string FileName { get; set; } = string.Empty;

    public string FullPath { get; set; } = string.Empty;

    public string DirectoryPath { get; set; } = string.Empty;

    public string Extension { get; set; } = string.Empty;

    public string Category { get; set; } = "Other";

    public long SizeBytes { get; set; }

    public string? Sha256Hash { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime ModifiedAt { get; set; }

    public DateTime IndexedAt { get; set; } = DateTime.Now;
}