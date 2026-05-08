using FileRecall.Core.Entities;
using System.Security.Cryptography;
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
                cancellationToken.ThrowIfCancellationRequested();

                var info = new FileInfo(path);
                var extension = info.Extension.ToLowerInvariant();

                return new IndexedFile
                {
                    FileName = info.Name,
                    FullPath = info.FullName,
                    DirectoryPath = info.DirectoryName ?? string.Empty,
                    Extension = extension,
                    Category = DetermineCategory(extension),
                    SizeBytes = info.Length,
                    CreatedAt = info.CreationTimeUtc,
                    ModifiedAt = info.LastWriteTimeUtc,
                    Sha256Hash = CalculateSha256Hash(info.FullName),
                    IndexedAt = DateTime.UtcNow
                };
            })
            .ToList()
            .AsReadOnly();

        return Task.FromResult<IReadOnlyList<IndexedFile>>(files);
    }

    /// <summary>
    /// Determines a broad file category based on the file extension.
    /// </summary>
    private static string DetermineCategory(string extension)
    {
        return extension switch
        {
            ".pdf" or ".doc" or ".docx" or ".txt" or ".rtf" or ".odt" => "Documents",
            ".xls" or ".xlsx" or ".csv" => "Spreadsheets",
            ".ppt" or ".pptx" => "Presentations",

            ".jpg" or ".jpeg" or ".png" or ".webp" or ".gif" or ".bmp" or ".svg" => "Images",
            ".mp4" or ".mov" or ".avi" or ".mkv" or ".webm" => "Videos",
            ".mp3" or ".wav" or ".flac" or ".aac" or ".ogg" => "Audio",

            ".cs" or ".razor" or ".js" or ".ts" or ".html" or ".css" or ".php" or ".py" or ".json" or ".xml" or ".sql" => "Code",

            ".zip" or ".rar" or ".7z" or ".tar" or ".gz" => "Archives",

            ".exe" or ".msi" => "Installers",

            _ => "Other"
        };
    }
    /// <summary>
    /// Calculates the SHA-256 hash of a file.
    /// Used for reliable duplicate detection.
    /// </summary>
    private static string CalculateSha256Hash(string filePath)
    {
        using var stream = File.OpenRead(filePath);
        var hashBytes = SHA256.HashData(stream);

        return Convert.ToHexString(hashBytes).ToLowerInvariant();
    }
}