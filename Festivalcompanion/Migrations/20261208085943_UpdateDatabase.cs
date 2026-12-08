using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Festivalcompanion.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.DropIndex(
                name: "IX_FestivalUsers_FestivalId_UserId",
                table: "FestivalUsers");

            migrationBuilder.AddColumn<int>(
                name: "FestivalUserId",
                table: "Wallet",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Wristbands",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    NfcUid = table.Column<string>(type: "text", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    UserId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Wristbands", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Wristbands_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Wallet_FestivalUserId",
                table: "Wallet",
                column: "FestivalUserId");

            migrationBuilder.CreateIndex(
                name: "IX_FestivalUsers_FestivalId",
                table: "FestivalUsers",
                column: "FestivalId");

            migrationBuilder.CreateIndex(
                name: "IX_Wristbands_UserId",
                table: "Wristbands",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Wallet_FestivalUsers_FestivalUserId",
                table: "Wallet",
                column: "FestivalUserId",
                principalTable: "FestivalUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Wallet_FestivalUsers_FestivalUserId",
                table: "Wallet");

            migrationBuilder.DropTable(
                name: "Wristbands");

            migrationBuilder.DropIndex(
                name: "IX_Wallet_FestivalUserId",
                table: "Wallet");

            migrationBuilder.DropIndex(
                name: "IX_FestivalUsers_FestivalId",
                table: "FestivalUsers");

            migrationBuilder.DropColumn(
                name: "FestivalUserId",
                table: "Wallet");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FestivalUsers_FestivalId_UserId",
                table: "FestivalUsers",
                columns: new[] { "FestivalId", "UserId" },
                unique: true);
        }
    }
}
