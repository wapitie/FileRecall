namespace FileRecall.Core.Services;

/// <summary>
/// Handles indexing files into the FileRecall database.
/// </summary>
public interface IFileIndexService
{
    Task<int> IndexInboxAsync(CancellationToken cancellationToken = default);
}