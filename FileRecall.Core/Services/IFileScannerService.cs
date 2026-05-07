using FileRecall.Core.Entities;

namespace FileRecall.Core.Services;

/// <summary>
/// Scans folders and returns file metadata that can be stored by FileRecall.
/// </summary>
public interface IFileScannerService
{
    Task<IReadOnlyList<IndexedFile>> ScanFolderAsync(string folderPath, CancellationToken cancellationToken = default);
}