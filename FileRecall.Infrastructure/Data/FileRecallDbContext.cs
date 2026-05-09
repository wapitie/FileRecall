using FileRecall.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace FileRecall.Infrastructure.Data;

/// <summary>
/// EF Core database context for FileRecall.
/// Stores indexed file metadata and later AI-generated metadata.
/// </summary>
public class FileRecallDbContext : DbContext
{
    public FileRecallDbContext(DbContextOptions<FileRecallDbContext> options)
        : base(options)
    {
    }

    public DbSet<IndexedFile> IndexedFiles => Set<IndexedFile>();

    public DbSet<ScanHistory> ScanHistories => Set<ScanHistory>();

    public DbSet<SuggestedAction> SuggestedActions => Set<SuggestedAction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<IndexedFile>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.Property(x => x.FileName)
                .IsRequired()
                .HasMaxLength(255);

            entity.Property(x => x.FullPath)
                .IsRequired();

            entity.Property(x => x.DirectoryPath)
                .IsRequired();

            entity.Property(x => x.Extension)
                .HasMaxLength(50);

            entity.Property(x => x.Category)
            .IsRequired()
            .HasMaxLength(100);

            entity.HasIndex(x => x.Category);

            entity.Property(x => x.Sha256Hash)
            .HasMaxLength(64);

            entity.HasIndex(x => x.Sha256Hash);

            entity.HasIndex(x => x.FullPath)
                .IsUnique();

            entity.HasIndex(x => x.FileName);
            entity.HasIndex(x => x.Extension);
        });

        modelBuilder.Entity<ScanHistory>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.Property(x => x.ScannedPath)
                .IsRequired();

            entity.Property(x => x.ErrorMessage)
                .HasMaxLength(2000);

            entity.HasIndex(x => x.StartedAt);
            entity.HasIndex(x => x.Succeeded);
        });

        modelBuilder.Entity<SuggestedAction>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.Property(x => x.ActionType)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(x => x.CurrentPath)
                .IsRequired();

            entity.Property(x => x.SuggestedPath);

            entity.Property(x => x.Reason)
                .IsRequired()
                .HasMaxLength(1000);

            entity.Property(x => x.Status)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasOne(x => x.IndexedFile)
                .WithMany()
                .HasForeignKey(x => x.IndexedFileId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasIndex(x => x.ActionType);
            entity.HasIndex(x => x.Status);
            entity.HasIndex(x => x.IndexedFileId);
        });
    }
}