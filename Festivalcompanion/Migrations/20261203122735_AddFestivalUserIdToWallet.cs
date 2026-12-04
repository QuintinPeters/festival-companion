using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Festivalcompanion.Migrations
{
    /// <inheritdoc />
    public partial class AddFestivalUserIdToWallet : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "FestivalUserId",
                table: "Wallet",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FestivalUserId",
                table: "Wallet");
        }
    }
}
