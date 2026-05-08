using FileRecall.Core.Entities;

namespace FileRecall.Core.Services;

/// <summary>
/// Handles indexing files into the FileRecall database.
/// </summary>
public interface IFileIndexService
{
    Task<ScanHistory> IndexInboxAsync(CancellationToken cancellationToken = default);
}