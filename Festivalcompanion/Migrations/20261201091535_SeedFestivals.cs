using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Festivalcompanion.Migrations
{
    /// <inheritdoc />
    public partial class SeedFestivals : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateOnly>(
                name: "StartDate",
                table: "Festivals",
                type: "date",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "EndDate",
                table: "Festivals",
                type: "date",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            migrationBuilder.InsertData(
                table: "Festivals",
                columns: new[] { "Id", "EndDate", "FestivalImage", "Location", "Name", "StartDate" },
                values: new object[,]
                {
                    { 1, new DateOnly(2027, 3, 28), "https://images.unsplash.com/photo-1506157786151-b8491531f063?auto=format&fit=crop&w=1600&q=85", "Schijndel", "Paaspop", new DateOnly(2027, 3, 26) },
                    { 2, new DateOnly(2027, 3, 28), "https://images.unsplash.com/photo-1470229722913-7c0e2dbbafd?auto=format&fit=crop&w=1600&q=85", "Amsterdam", "DGTL", new DateOnly(2027, 3, 26) },
                    { 3, new DateOnly(2027, 6, 13), "https://images.unsplash.com/photo-1501386761578-eac5c94b800a?auto=format&fit=crop&w=1600&q=85", "Hilvarenbeek", "Best Kept Secret", new DateOnly(2027, 6, 11) },
                    { 4, new DateOnly(2027, 6, 20), "https://images.unsplash.com/photo-1459749411175-04bf5292ceea?auto=format&fit=crop&w=1600&q=85", "Landgraaf", "Pinkpop", new DateOnly(2027, 6, 18) },
                    { 5, new DateOnly(2027, 6, 27), "https://images.unsplash.com/photo-1507874457470-272b3c8d8ee2?auto=format&fit=crop&w=1600&q=85", "Biddinghuizen", "Defqon.1", new DateOnly(2027, 6, 24) },
                    { 6, new DateOnly(2027, 6, 26), "https://images.unsplash.com/photo-1492684223066-81342ee5ff30?auto=format&fit=crop&w=1600&q=85", "Brouwersdam", "Concert at SEA", new DateOnly(2027, 6, 24) },
                    { 7, new DateOnly(2027, 7, 4), "https://images.unsplash.com/photo-1506157786151-b8491531f063?auto=format&fit=crop&w=1600&q=85", "Beuningen", "Down The Rabbit Hole", new DateOnly(2027, 7, 2) },
                    { 8, new DateOnly(2027, 7, 11), "https://images.unsplash.com/photo-1470229722913-7c0e2dbbafd?auto=format&fit=crop&w=1600&q=85", "Hilvarenbeek", "Awakenings Festival", new DateOnly(2027, 7, 9) },
                    { 9, new DateOnly(2027, 7, 11), "https://images.unsplash.com/photo-1501386761578-eac5c94b800a?auto=format&fit=crop&w=1600&q=85", "Rotterdam", "North Sea Jazz", new DateOnly(2027, 7, 9) },
                    { 10, new DateOnly(2027, 7, 18), "https://images.unsplash.com/photo-1459749411175-04bf5292ceea?auto=format&fit=crop&w=1600&q=85", "Lichtenvoorde", "Zwarte Cross", new DateOnly(2027, 7, 15) },
                    { 11, new DateOnly(2027, 8, 1), "https://images.unsplash.com/photo-1507874457470-272b3c8d8ee2?auto=format&fit=crop&w=1600&q=85", "Amsterdam", "Dekmantel", new DateOnly(2027, 7, 28) },
                    { 12, new DateOnly(2027, 8, 1), "https://images.unsplash.com/photo-1492684223066-81342ee5ff30?auto=format&fit=crop&w=1600&q=85", "Roermond", "Solar Weekend", new DateOnly(2027, 7, 29) },
                    { 13, new DateOnly(2027, 8, 22), "https://images.unsplash.com/photo-1506157786151-b8491531f063?auto=format&fit=crop&w=1600&q=85", "Biddinghuizen", "Lowlands", new DateOnly(2027, 8, 20) },
                    { 14, new DateOnly(2027, 8, 29), "https://images.unsplash.com/photo-1470229722913-7c0e2dbbafd?auto=format&fit=crop&w=1600&q=85", "Haarlemmermeer", "Mysteryland", new DateOnly(2027, 8, 27) },
                    { 15, new DateOnly(2027, 8, 29), "https://images.unsplash.com/photo-1501386761578-eac5c94b800a?auto=format&fit=crop&w=1600&q=85", "Hilvarenbeek", "Decibel Outdoor", new DateOnly(2027, 8, 27) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Festivals",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Festivals",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Festivals",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Festivals",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Festivals",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Festivals",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Festivals",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Festivals",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Festivals",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Festivals",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Festivals",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Festivals",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Festivals",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Festivals",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Festivals",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.AlterColumn<DateTime>(
                name: "StartDate",
                table: "Festivals",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateOnly),
                oldType: "date");

            migrationBuilder.AlterColumn<DateTime>(
                name: "EndDate",
                table: "Festivals",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateOnly),
                oldType: "date");
        }
    }
}
