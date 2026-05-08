using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FileRecall.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSuggestedActions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SuggestedActions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    IndexedFileId = table.Column<Guid>(type: "TEXT", nullable: false),
                    ActionType = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    CurrentPath = table.Column<string>(type: "TEXT", nullable: false),
                    SuggestedPath = table.Column<string>(type: "TEXT", nullable: true),
                    Reason = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: false),
                    Status = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ResolvedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SuggestedActions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SuggestedActions_IndexedFiles_IndexedFileId",
                        column: x => x.IndexedFileId,
                        principalTable: "IndexedFiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SuggestedActions_ActionType",
                table: "SuggestedActions",
                column: "ActionType");

            migrationBuilder.CreateIndex(
                name: "IX_SuggestedActions_IndexedFileId",
                table: "SuggestedActions",
                column: "IndexedFileId");

            migrationBuilder.CreateIndex(
                name: "IX_SuggestedActions_Status",
                table: "SuggestedActions",
                column: "Status");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SuggestedActions");
        }
    }
}
