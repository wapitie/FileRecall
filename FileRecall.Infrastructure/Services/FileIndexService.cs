using FileRecall.Core.Entities;
using FileRecall.Core.Services;
using FileRecall.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using FileRecall.Core.Constants;

namespace FileRecall.Infrastructure.Services;

/// <summary>
/// Coordinates folder scanning and database updates.
/// Existing files are updated. New files are inserted.
/// Each scan is stored in ScanHistory.
/// </summary>
public class FileIndexService : IFileIndexService
{
    private readonly FileRecallDbContext _dbContext;
    private readonly IFileScannerService _fileScannerService;
    private readonly IConfiguration _configuration;

    public FileIndexService(
        FileRecallDbContext dbContext,
        IFileScannerService fileScannerService,
        IConfiguration configuration)
    {
        _dbContext = dbContext;
        _fileScannerService = fileScannerService;
        _configuration = configuration;
    }

    public async Task<ScanHistory> IndexInboxAsync(CancellationToken cancellationToken = default)
    {
        var startedAt = DateTime.UtcNow;
        var inboxPath = _configuration["FileRecall:InboxPath"];

        var scanHistory = new ScanHistory
        {
            StartedAt = startedAt,
            ScannedPath = inboxPath ?? string.Empty,
            Succeeded = false
        };

        try
        {
            if (string.IsNullOrWhiteSpace(inboxPath))
            {
                throw new InvalidOperationException("FileRecall:InboxPath is not configured.");
            }

            var scannedFiles = await _fileScannerService.ScanFolderAsync(inboxPath, cancellationToken);

            var existingFiles = await _dbContext.IndexedFiles
                .ToDictionaryAsync(x => x.FullPath, cancellationToken);

            var changedCount = 0;

            foreach (var scannedFile in scannedFiles)
            {
                cancellationToken.ThrowIfCancellationRequested();

                if (existingFiles.TryGetValue(scannedFile.FullPath, out var existingFile))
                {
                    var hasChanges =
                   existingFile.FileName != scannedFile.FileName ||
                   existingFile.DirectoryPath != scannedFile.DirectoryPath ||
                   existingFile.Extension != scannedFile.Extension ||
                   existingFile.Category != scannedFile.Category ||
                   existingFile.Sha256Hash != scannedFile.Sha256Hash ||
                   existingFile.SizeBytes != scannedFile.SizeBytes ||
                   existingFile.CreatedAt != scannedFile.CreatedAt ||
                   existingFile.ModifiedAt != scannedFile.ModifiedAt;

                    if (!hasChanges)
                    {
                        continue;
                    }

                    existingFile.FileName = scannedFile.FileName;
                    existingFile.DirectoryPath = scannedFile.DirectoryPath;
                    existingFile.Extension = scannedFile.Extension;
                    existingFile.Category = scannedFile.Category;
                    existingFile.Sha256Hash = scannedFile.Sha256Hash;
                    existingFile.SizeBytes = scannedFile.SizeBytes;
                    existingFile.CreatedAt = scannedFile.CreatedAt;
                    existingFile.ModifiedAt = scannedFile.ModifiedAt;
                    existingFile.IndexedAt = DateTime.UtcNow;

                    changedCount++;
                }
                else
                {
                    _dbContext.IndexedFiles.Add(scannedFile);
                    changedCount++;
                }
            }
            var scannedPaths = scannedFiles
                .Select(x => x.FullPath)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            var staleFiles = await _dbContext.IndexedFiles
                .Where(x => !scannedPaths.Contains(x.FullPath))
                .ToListAsync(cancellationToken);

            if (staleFiles.Count > 0)
            {
                _dbContext.IndexedFiles.RemoveRange(staleFiles);
                changedCount += staleFiles.Count;
            }
            await _dbContext.SaveChangesAsync(cancellationToken);

            var outdatedSuggestions = await _dbContext.SuggestedActions
                .Where(x => x.Status == SuggestionStatuses.Pending && x.IndexedFileId == null)
                .ToListAsync(cancellationToken);

            foreach (var suggestion in outdatedSuggestions)
            {
                suggestion.Status = SuggestionStatuses.Outdated;
                suggestion.ResolvedAt = DateTime.UtcNow;
            }

            scanHistory.FinishedAt = DateTime.UtcNow;
            scanHistory.FilesFound = scannedFiles.Count;
            scanHistory.FilesChanged = changedCount;
            scanHistory.Succeeded = true;

            _dbContext.ScanHistories.Add(scanHistory);

            await _dbContext.SaveChangesAsync(cancellationToken);

            return scanHistory;
        }
        catch (Exception ex)
        {
            scanHistory.FinishedAt = DateTime.UtcNow;
            scanHistory.ErrorMessage = ex.Message;
            scanHistory.Succeeded = false;

            _dbContext.ScanHistories.Add(scanHistory);

            await _dbContext.SaveChangesAsync(CancellationToken.None);

            return scanHistory;
        }
    }
}