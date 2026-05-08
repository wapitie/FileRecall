using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FileRecall.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddFileCategory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Category",
                table: "IndexedFiles",
                type: "TEXT",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_IndexedFiles_Category",
                table: "IndexedFiles",
                column: "Category");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_IndexedFiles_Category",
                table: "IndexedFiles");

            migrationBuilder.DropColumn(
                name: "Category",
                table: "IndexedFiles");
        }
    }
}
