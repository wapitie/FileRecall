using FileRecall.Core.Entities;
using FileRecall.Core.Services;
using FileRecall.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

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
            .GroupBy(file => new
            {
                FileName = file.FileName.ToLowerInvariant(),
                file.SizeBytes
            })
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
                    action.IndexedFileId == duplicateCandidate.Id &&
                    action.ActionType == "DuplicateCandidate" &&
                    action.Status == "Pending",
                    cancellationToken);

                if (alreadyExists)
                {
                    continue;
                }

                var suggestion = new SuggestedAction
                {
                    IndexedFileId = duplicateCandidate.Id,
                    ActionType = "DuplicateCandidate",
                    CurrentPath = duplicateCandidate.FullPath,
                    SuggestedPath = suggestedOriginal.FullPath,
                    Reason = $"Possible duplicate of '{suggestedOriginal.FullPath}' because both files have the same name and size.",
                    Status = "Pending",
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