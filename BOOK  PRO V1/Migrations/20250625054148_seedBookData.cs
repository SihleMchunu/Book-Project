using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BOOK__PRO_V1.Migrations
{
    /// <inheritdoc />
    public partial class seedBookData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "Author", "Description", "Genre", "ISBN", "Price", "PublishedDate", "Title" },
                values: new object[,]
                {
                    { 1, "Lena Marlowe", "A detective unravels secrets buried in a small coastal town.", "Mystery", "9781234567891", 189.99m, new DateTime(2015, 9, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Whispers of the Forgotten" },
                    { 2, "Tariq Dlamini", "Love and betrayal during a time of war in 1940s Africa.", "Historical Fiction", "9781234567892", 209.99m, new DateTime(2020, 3, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Beneath Crimson Skies" },
                    { 3, "Zoe Nakamura", "A hacker discovers a hidden world inside the metanet.", "Science Fiction", "9781234567893", 249.99m, new DateTime(2023, 7, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Digital Mirage" },
                    { 4, "Jabu Nkosi", "An anthropologist's journey across Africa changes her forever.", "Adventure", "9781234567894", 179.99m, new DateTime(2017, 11, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Echoes of the Savannah" },
                    { 5, "Emma Blake", "Two strangers meet under the same sky, worlds apart.", "Romance", "9781234567895", 199.50m, new DateTime(2021, 2, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Starlit Minds" },
                    { 6, "Liam Patel", "An ex-agent must stop a rogue AI before it goes global.", "Thriller", "9781234567896", 220.00m, new DateTime(2022, 8, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Code of Shadows" },
                    { 7, "Amara Leigh", "A kingdom of flowers holds the power to stop time.", "Fantasy", "9781234567897", 175.00m, new DateTime(2019, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Glass Garden" },
                    { 8, "Noah Singh", "In the future, knowledge is currency—and someone is stealing it.", "Science Fiction", "9781234567898", 230.99m, new DateTime(2018, 12, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "The Archive" },
                    { 9, "Naledi Khumalo", "A family’s rise from hardship in rural KwaZulu-Natal.", "Drama", "9781234567899", 165.75m, new DateTime(2016, 4, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Roots of Fire" },
                    { 10, "Yusuf Hart", "A thought-provoking journey into time, space, and meaning.", "Philosophy", "9781234567810", 245.00m, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "The Infinite Thread" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 10);
        }
    }
}
