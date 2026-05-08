namespace FileRecall.Core.Services;

/// <summary>
/// Detects likely duplicate files and stores safe review suggestions.
/// </summary>
public interface IDuplicateDetectionService
{
    Task<int> GenerateDuplicateSuggestionsAsync(CancellationToken cancellationToken = default);
}