using FileRecall.Core.Entities;
using FileRecall.Core.Services;
using FileRecall.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using FileRecall.Core.Constants;

namespace FileRecall.Infrastructure.Services;

/// <summary>
/// Detects likely duplicate files based on simple metadata rules.
/// Current rule: same file name and same file size.
/// </summary>
public class DuplicateDetectionService : IDuplicateDetectionService
{
    private readonly FileRecallDbContext _dbContext;

    public DuplicateDetectionService(FileRecallDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<int> GenerateDuplicateSuggestionsAsync(CancellationToken cancellationToken = default)
    {
        var files = await _dbContext.IndexedFiles
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var duplicateGroups = files
            .Where(file => !string.IsNullOrWhiteSpace(file.Sha256Hash))
            .GroupBy(file => file.Sha256Hash)
            .Where(group => group.Count() > 1)
            .ToList();

        var createdCount = 0;

        foreach (var group in duplicateGroups)
        {
            var orderedFiles = group
                .OrderBy(file => file.FullPath.Length)
                .ThenBy(file => file.FullPath)
                .ToList();

            var suggestedOriginal = orderedFiles.First();

            foreach (var duplicateCandidate in orderedFiles.Skip(1))
            {
                cancellationToken.ThrowIfCancellationRequested();

                var alreadyExists = await _dbContext.SuggestedActions.AnyAsync(action =>
                    action.IndexedFileId.HasValue &&
                    action.IndexedFileId.Value == duplicateCandidate.Id &&
                    action.ActionType == SuggestionActionTypes.DuplicateCandidate &&
                    action.Status == SuggestionStatuses.Pending,
                    cancellationToken);

                if (alreadyExists)
                {
                    continue;
                }

                var suggestion = new SuggestedAction
                {
                    IndexedFileId = duplicateCandidate.Id,
                    ActionType = SuggestionActionTypes.DuplicateCandidate,
                    CurrentPath = duplicateCandidate.FullPath,
                    SuggestedPath = suggestedOriginal.FullPath,
                    Reason = $"Likely duplicate of '{suggestedOriginal.FullPath}' because both files have the same SHA-256 content hash.",
                    Status = SuggestionStatuses.Pending,
                    CreatedAt = DateTime.UtcNow
                };

                _dbContext.SuggestedActions.Add(suggestion);
                createdCount++;
            }
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return createdCount;
    }
}