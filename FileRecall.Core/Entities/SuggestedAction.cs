namespace FileRecall.Core.Entities;
using FileRecall.Core.Constants;

/// <summary>
/// Represents a safe, reviewable action suggested by FileRecall.
/// Actions are never executed automatically.
/// </summary>
public class SuggestedAction
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid? IndexedFileId { get; set; }

    public IndexedFile? IndexedFile { get; set; }

    public string ActionType { get; set; } = string.Empty;

    public string CurrentPath { get; set; } = string.Empty;

    public string? SuggestedPath { get; set; }

    public string Reason { get; set; } = string.Empty;

    public string Status { get; set; } = SuggestionStatuses.Pending;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? ResolvedAt { get; set; }
}