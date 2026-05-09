using FileRecall.Core.Entities;

namespace FileRecall.Core.Services;

/// <summary>
/// Handles suggestion review workflow.
/// </summary>
public interface ISuggestionService
{
    Task<IReadOnlyList<SuggestedAction>> GetSuggestionsAsync(CancellationToken cancellationToken = default);

    Task MarkAsReviewedAsync(Guid suggestionId, CancellationToken cancellationToken = default);

    Task IgnoreAsync(Guid suggestionId, CancellationToken cancellationToken = default);

    Task ResetToPendingAsync(Guid suggestionId, CancellationToken cancellationToken = default);

    Task MarkOutdatedSuggestionsAsync(CancellationToken cancellationToken = default);

    Task<int> DeleteOutdatedAsync(CancellationToken cancellationToken = default);

    Task<int> DeleteIgnoredAsync(CancellationToken cancellationToken = default);

    Task<int> DeleteResolvedAsync(CancellationToken cancellationToken = default);
}