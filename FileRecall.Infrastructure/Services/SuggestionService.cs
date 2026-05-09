using FileRecall.Core.Constants;
using FileRecall.Core.Entities;
using FileRecall.Core.Services;
using FileRecall.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FileRecall.Infrastructure.Services;

/// <summary>
/// Handles safe review workflow for generated suggestions.
/// Does not execute file actions.
/// </summary>
public class SuggestionService : ISuggestionService
{
    private readonly FileRecallDbContext _dbContext;

    public SuggestionService(FileRecallDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<SuggestedAction>> GetSuggestionsAsync(
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.SuggestedActions
            .Include(x => x.IndexedFile)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task MarkAsReviewedAsync(Guid suggestionId, CancellationToken cancellationToken = default)
    {
        await UpdateStatusAsync(suggestionId, SuggestionStatuses.Reviewed, cancellationToken);
    }

    public async Task IgnoreAsync(Guid suggestionId, CancellationToken cancellationToken = default)
    {
        await UpdateStatusAsync(suggestionId, SuggestionStatuses.Ignored, cancellationToken);
    }

    public async Task ResetToPendingAsync(Guid suggestionId, CancellationToken cancellationToken = default)
    {
        var suggestion = await _dbContext.SuggestedActions
            .FirstOrDefaultAsync(x => x.Id == suggestionId, cancellationToken);

        if (suggestion is null)
        {
            return;
        }

        if (suggestion.IndexedFileId is null)
        {
            return;
        }

        suggestion.Status = SuggestionStatuses.Pending;
        suggestion.ResolvedAt = null;

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task MarkOutdatedSuggestionsAsync(CancellationToken cancellationToken = default)
    {
        var pendingSuggestionsWithoutFile = await _dbContext.SuggestedActions
            .Where(x =>
                x.Status == SuggestionStatuses.Pending &&
                x.IndexedFileId == null)
            .ToListAsync(cancellationToken);

        foreach (var suggestion in pendingSuggestionsWithoutFile)
        {
            suggestion.Status = SuggestionStatuses.Outdated;
            suggestion.ResolvedAt = DateTime.UtcNow;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task UpdateStatusAsync(
        Guid suggestionId,
        string status,
        CancellationToken cancellationToken)
    {
        var suggestion = await _dbContext.SuggestedActions
            .FirstOrDefaultAsync(x => x.Id == suggestionId, cancellationToken);

        if (suggestion is null)
        {
            return;
        }

        suggestion.Status = status;
        suggestion.ResolvedAt = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}