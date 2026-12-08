using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Festivalcompanion.Migrations
{
    /// <inheritdoc />
    public partial class AddFestivalUserToWallet : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Wallet_FestivalUserId",
                table: "Wallet",
                column: "FestivalUserId");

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

            migrationBuilder.DropIndex(
                name: "IX_Wallet_FestivalUserId",
                table: "Wallet");
        }
    }
}
