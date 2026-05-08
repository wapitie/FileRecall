using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FileRecall.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddFileHash : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Sha256Hash",
                table: "IndexedFiles",
                type: "TEXT",
                maxLength: 64,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_IndexedFiles_Sha256Hash",
                table: "IndexedFiles",
                column: "Sha256Hash");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_IndexedFiles_Sha256Hash",
                table: "IndexedFiles");

            migrationBuilder.DropColumn(
                name: "Sha256Hash",
                table: "IndexedFiles");
        }
    }
}
