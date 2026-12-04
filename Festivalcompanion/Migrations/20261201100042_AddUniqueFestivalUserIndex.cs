using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Festivalcompanion.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueFestivalUserIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_FestivalUsers_FestivalId_UserId",
                table: "FestivalUsers",
                columns: new[] { "FestivalId", "UserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FestivalUsers_UserId",
                table: "FestivalUsers",
                column: "UserId");
        }
        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_FestivalUsers_FestivalId_UserId",
                table: "FestivalUsers");

            migrationBuilder.DropIndex(
                name: "IX_FestivalUsers_UserId",
                table: "FestivalUsers");
        }
    }
}
