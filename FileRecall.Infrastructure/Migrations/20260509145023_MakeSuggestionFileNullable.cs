using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FileRecall.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class MakeSuggestionFileNullable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SuggestedActions_IndexedFiles_IndexedFileId",
                table: "SuggestedActions");

            migrationBuilder.AlterColumn<Guid>(
                name: "IndexedFileId",
                table: "SuggestedActions",
                type: "TEXT",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "TEXT");

            migrationBuilder.AddForeignKey(
                name: "FK_SuggestedActions_IndexedFiles_IndexedFileId",
                table: "SuggestedActions",
                column: "IndexedFileId",
                principalTable: "IndexedFiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SuggestedActions_IndexedFiles_IndexedFileId",
                table: "SuggestedActions");

            migrationBuilder.AlterColumn<Guid>(
                name: "IndexedFileId",
                table: "SuggestedActions",
                type: "TEXT",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "TEXT",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_SuggestedActions_IndexedFiles_IndexedFileId",
                table: "SuggestedActions",
                column: "IndexedFileId",
                principalTable: "IndexedFiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
