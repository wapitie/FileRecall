using FileRecall.Core.Entities;
using FileRecall.Core.Services;

namespace FileRecall.Infrastructure.Services;

/// <summary>
/// Scans a folder recursively and converts discovered files into IndexedFile objects.
/// </summary>
public class FileScannerService : IFileScannerService
{
    public Task<IReadOnlyList<IndexedFile>> ScanFolderAsync(
        string folderPath,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(folderPath))
        {
            throw new ArgumentException("Folder path cannot be empty.", nameof(folderPath));
        }

        if (!Directory.Exists(folderPath))
        {
            throw new DirectoryNotFoundException($"Folder does not exist: {folderPath}");
        }

        var files = Directory
            .EnumerateFiles(folderPath, "*", SearchOption.AllDirectories)
            .Select(path =>
            {
                var info = new FileInfo(path);

                return new IndexedFile
                {
                    FileName = info.Name,
                    FullPath = info.FullName,
                    DirectoryPath = info.DirectoryName ?? string.Empty,
                    Extension = info.Extension,
                    SizeBytes = info.Length,
                    CreatedAt = info.CreationTimeUtc,
                    ModifiedAt = info.LastWriteTimeUtc,
                    IndexedAt = DateTime.UtcNow
                };
            })
            .ToList()
            .AsReadOnly();

        return Task.FromResult<IReadOnlyList<IndexedFile>>(files);
    }
}