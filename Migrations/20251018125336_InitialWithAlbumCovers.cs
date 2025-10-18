using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace VinylCollectionManager.Migrations
{
    /// <inheritdoc />
    public partial class InitialWithAlbumCovers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "VinylRecords",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Genre = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    ReleaseYear = table.Column<int>(type: "INTEGER", nullable: false),
                    Format = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Label = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    IsWishlist = table.Column<bool>(type: "INTEGER", nullable: false),
                    CoverImageUrl = table.Column<string>(type: "TEXT", nullable: true),
                    Condition = table.Column<int>(type: "INTEGER", nullable: true),
                    Title = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Artist = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    DateAdded = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Price = table.Column<decimal>(type: "TEXT", nullable: false),
                    Notes = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VinylRecords", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "VinylRecords",
                columns: new[] { "Id", "Artist", "Condition", "CoverImageUrl", "DateAdded", "Format", "Genre", "IsWishlist", "Label", "Notes", "Price", "ReleaseYear", "Title" },
                values: new object[,]
                {
                    { 1, "The Beatles", 9, "https://upload.wikimedia.org/wikipedia/en/4/42/Beatles_-_Abbey_Road.jpg", new DateTime(2024, 9, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "LP", "Rock", false, "Apple Records", null, 45.99m, 1969, "Abbey Road" },
                    { 2, "Pink Floyd", 10, "https://upload.wikimedia.org/wikipedia/en/3/3b/Dark_Side_of_the_Moon.png", new DateTime(2024, 9, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "LP", "Progressive Rock", false, "Harvest Records", null, 52.50m, 1973, "Dark Side of the Moon" },
                    { 3, "Michael Jackson", 8, "https://upload.wikimedia.org/wikipedia/en/5/55/Michael_Jackson_-_Thriller.png", new DateTime(2024, 10, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "LP", "Pop", false, "Epic Records", null, 38.00m, 1982, "Thriller" },
                    { 4, "Fleetwood Mac", 9, "https://upload.wikimedia.org/wikipedia/en/f/fb/FMacRumours.PNG", new DateTime(2024, 10, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "LP", "Rock", false, "Warner Bros", null, 42.00m, 1977, "Rumours" },
                    { 5, "Miles Davis", 10, "https://upload.wikimedia.org/wikipedia/en/9/9c/MilesDavisKindofBlue.jpg", new DateTime(2024, 10, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "LP", "Jazz", false, "Columbia", null, 55.00m, 1959, "Kind of Blue" },
                    { 6, "Nirvana", 8, "https://upload.wikimedia.org/wikipedia/en/b/b7/NirvanaNevermindalbumcover.jpg", new DateTime(2024, 10, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "LP", "Alternative", false, "DGC Records", null, 35.00m, 1991, "Nevermind" },
                    { 7, "Daft Punk", 10, "https://upload.wikimedia.org/wikipedia/en/a/a7/Random_Access_Memories.jpg", new DateTime(2024, 10, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "LP", "Electronic", false, "Columbia", null, 48.00m, 2013, "Random Access Memories" },
                    { 8, "John Coltrane", 9, "https://upload.wikimedia.org/wikipedia/en/6/68/Blue_train_album_cover.jpg", new DateTime(2024, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "LP", "Jazz", false, "Blue Note", null, 62.00m, 1957, "Blue Train" },
                    { 9, "The Velvet Underground", 8, "https://upload.wikimedia.org/wikipedia/en/4/4b/The_Velvet_Underground_and_Nico.jpg", new DateTime(2024, 9, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "LP", "Alternative", false, "Verve", null, 58.00m, 1967, "The Velvet Underground & Nico" },
                    { 10, "Daft Punk", 9, "https://upload.wikimedia.org/wikipedia/en/2/27/Daft_Punk_-_Discovery.png", new DateTime(2024, 10, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "LP", "Electronic", false, "Virgin", null, 44.00m, 2001, "Discovery" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "VinylRecords");
        }
    }
}
