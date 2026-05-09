using FileRecall.Core.Constants;
using FileRecall.Core.Services;
using FileRecall.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FileRecall.Infrastructure.Services;

/// <summary>
/// Reads aggregated dashboard data from the FileRecall database.
/// </summary>
public class DashboardService : IDashboardService
{
    private readonly FileRecallDbContext _dbContext;

    public DashboardService(FileRecallDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<DashboardSummary> GetSummaryAsync(CancellationToken cancellationToken = default)
    {
        var files = await _dbContext.IndexedFiles
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var suggestions = await _dbContext.SuggestedActions
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var lastScan = await _dbContext.ScanHistories
            .AsNoTracking()
            .OrderByDescending(x => x.FinishedAt)
            .FirstOrDefaultAsync(cancellationToken);

        return new DashboardSummary
        {
            TotalFiles = files.Count,
            TotalSizeBytes = files.Sum(x => x.SizeBytes),

            PendingSuggestions = suggestions.Count(x => x.Status == SuggestionStatuses.Pending),
            ReviewedSuggestions = suggestions.Count(x => x.Status == SuggestionStatuses.Reviewed),
            IgnoredSuggestions = suggestions.Count(x => x.Status == SuggestionStatuses.Ignored),
            OutdatedSuggestions = suggestions.Count(x => x.Status == SuggestionStatuses.Outdated),

            LastScanFinishedAt = lastScan?.FinishedAt,
            LastScanSucceeded = lastScan?.Succeeded,
            LastScanFilesFound = lastScan?.FilesFound,
            LastScanFilesChanged = lastScan?.FilesChanged,

            Categories = files
                .GroupBy(x => x.Category)
                .Select(group => new CategorySummary
                {
                    Category = group.Key,
                    FileCount = group.Count(),
                    SizeBytes = group.Sum(x => x.SizeBytes)
                })
                .OrderByDescending(x => x.FileCount)
                .ToList()
        };
    }
}