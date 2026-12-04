using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Festivalcompanion.Migrations
{
    /// <inheritdoc />
    public partial class AddFestivalImageColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FestivalImage",
                table: "Festivals",
                type: "text",
                nullable: true,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FestivalImage",
                table: "Festivals");
        }
    }
}
