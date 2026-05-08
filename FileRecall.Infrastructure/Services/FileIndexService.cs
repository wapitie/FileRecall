using FileRecall.Core.Services;
using FileRecall.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace FileRecall.Infrastructure.Services;

/// <summary>
/// Coordinates folder scanning and database updates.
/// Existing files are updated. New files are inserted.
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

    public async Task<int> IndexInboxAsync(CancellationToken cancellationToken = default)
    {
        var inboxPath = _configuration["FileRecall:InboxPath"];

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
                existingFile.FileName = scannedFile.FileName;
                existingFile.DirectoryPath = scannedFile.DirectoryPath;
                existingFile.Extension = scannedFile.Extension;
                existingFile.Category = scannedFile.Category;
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

        await _dbContext.SaveChangesAsync(cancellationToken);

        return changedCount;
    }
}