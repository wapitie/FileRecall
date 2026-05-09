namespace FileRecall.Core.Services;

/// <summary>
/// Provides summary data for the FileRecall dashboard.
/// </summary>
public interface IDashboardService
{
    Task<DashboardSummary> GetSummaryAsync(CancellationToken cancellationToken = default);
}

/// <summary>
/// Summary data shown on the FileRecall dashboard.
/// </summary>
public class DashboardSummary
{
    public int TotalFiles { get; set; }

    public long TotalSizeBytes { get; set; }

    public int PendingSuggestions { get; set; }

    public int ReviewedSuggestions { get; set; }

    public int IgnoredSuggestions { get; set; }

    public int OutdatedSuggestions { get; set; }

    public DateTime? LastScanFinishedAt { get; set; }

    public bool? LastScanSucceeded { get; set; }

    public int? LastScanFilesFound { get; set; }

    public int? LastScanFilesChanged { get; set; }

    public List<CategorySummary> Categories { get; set; } = [];
}

/// <summary>
/// File count and size grouped by category.
/// </summary>
public class CategorySummary
{
    public string Category { get; set; } = string.Empty;

    public int FileCount { get; set; }

    public long SizeBytes { get; set; }
}