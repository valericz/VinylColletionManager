using Microsoft.EntityFrameworkCore;
using VinylCollectionManager.Data.Models;

namespace VinylCollectionManager.Data
{
    /// <summary>
    /// Entity Framework DbContext for Vinyl Collection
    /// EF Core数据库上下文
    /// </summary>
    public class VinylDbContext : DbContext
    {
        // Constructor with DbContextOptions (FIXED - This was missing!)
        // 带DbContextOptions的构造函数（修复 - 之前缺少这个！）
        public VinylDbContext(DbContextOptions<VinylDbContext> options)
            : base(options)
        {
        }

        // DbSet for VinylRecord (uses Generic Collection)
        public DbSet<VinylRecord> VinylRecords { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure VinylRecord entity
            modelBuilder.Entity<VinylRecord>(entity =>
            {
                entity.ToTable("VinylRecords");
                entity.HasKey(e => e.Id);

                // Seed data with album covers
                entity.HasData(
                    new VinylRecord
                    {
                        Id = 1,
                        Title = "Abbey Road",
                        Artist = "The Beatles",
                        Genre = "Rock",
                        ReleaseYear = 1969,
                        Format = "LP",
                        Label = "Apple Records",
                        Price = 45.99m,
                        DateAdded = new DateTime(2024, 9, 18),
                        Condition = 9,
                        IsWishlist = false,
                        CoverImageUrl = "https://upload.wikimedia.org/wikipedia/en/4/42/Beatles_-_Abbey_Road.jpg"
                    },
                    new VinylRecord
                    {
                        Id = 2,
                        Title = "Dark Side of the Moon",
                        Artist = "Pink Floyd",
                        Genre = "Progressive Rock",
                        ReleaseYear = 1973,
                        Format = "LP",
                        Label = "Harvest Records",
                        Price = 52.50m,
                        DateAdded = new DateTime(2024, 9, 28),
                        Condition = 10,
                        IsWishlist = false,
                        CoverImageUrl = "https://upload.wikimedia.org/wikipedia/en/3/3b/Dark_Side_of_the_Moon.png"
                    },
                    new VinylRecord
                    {
                        Id = 3,
                        Title = "Thriller",
                        Artist = "Michael Jackson",
                        Genre = "Pop",
                        ReleaseYear = 1982,
                        Format = "LP",
                        Label = "Epic Records",
                        Price = 38.00m,
                        DateAdded = new DateTime(2024, 10, 3),
                        Condition = 8,
                        IsWishlist = false,
                        CoverImageUrl = "https://upload.wikimedia.org/wikipedia/en/5/55/Michael_Jackson_-_Thriller.png"
                    },
                    new VinylRecord
                    {
                        Id = 4,
                        Title = "Rumours",
                        Artist = "Fleetwood Mac",
                        Genre = "Rock",
                        ReleaseYear = 1977,
                        Format = "LP",
                        Label = "Warner Bros",
                        Price = 42.00m,
                        DateAdded = new DateTime(2024, 10, 10),
                        Condition = 9,
                        IsWishlist = false,
                        CoverImageUrl = "https://upload.wikimedia.org/wikipedia/en/f/fb/FMacRumours.PNG"
                    },
                    new VinylRecord
                    {
                        Id = 5,
                        Title = "Kind of Blue",
                        Artist = "Miles Davis",
                        Genre = "Jazz",
                        ReleaseYear = 1959,
                        Format = "LP",
                        Label = "Columbia",
                        Price = 55.00m,
                        DateAdded = new DateTime(2024, 10, 5),
                        Condition = 10,
                        IsWishlist = false,
                        CoverImageUrl = "https://upload.wikimedia.org/wikipedia/en/9/9c/MilesDavisKindofBlue.jpg"
                    },
                    new VinylRecord
                    {
                        Id = 6,
                        Title = "Nevermind",
                        Artist = "Nirvana",
                        Genre = "Alternative",
                        ReleaseYear = 1991,
                        Format = "LP",
                        Label = "DGC Records",
                        Price = 35.00m,
                        DateAdded = new DateTime(2024, 10, 12),
                        Condition = 8,
                        IsWishlist = false,
                        CoverImageUrl = "https://upload.wikimedia.org/wikipedia/en/b/b7/NirvanaNevermindalbumcover.jpg"
                    },
                    new VinylRecord
                    {
                        Id = 7,
                        Title = "Random Access Memories",
                        Artist = "Daft Punk",
                        Genre = "Electronic",
                        ReleaseYear = 2013,
                        Format = "LP",
                        Label = "Columbia",
                        Price = 48.00m,
                        DateAdded = new DateTime(2024, 10, 15),
                        Condition = 10,
                        IsWishlist = false,
                        CoverImageUrl = "https://upload.wikimedia.org/wikipedia/en/a/a7/Random_Access_Memories.jpg"
                    },
                    new VinylRecord
                    {
                        Id = 8,
                        Title = "Blue Train",
                        Artist = "John Coltrane",
                        Genre = "Jazz",
                        ReleaseYear = 1957,
                        Format = "LP",
                        Label = "Blue Note",
                        Price = 62.00m,
                        DateAdded = new DateTime(2024, 10, 8),
                        Condition = 9,
                        IsWishlist = false,
                        CoverImageUrl = "https://upload.wikimedia.org/wikipedia/en/6/68/Blue_train_album_cover.jpg"
                    },
                    new VinylRecord
                    {
                        Id = 9,
                        Title = "The Velvet Underground & Nico",
                        Artist = "The Velvet Underground",
                        Genre = "Alternative",
                        ReleaseYear = 1967,
                        Format = "LP",
                        Label = "Verve",
                        Price = 58.00m,
                        DateAdded = new DateTime(2024, 9, 25),
                        Condition = 8,
                        IsWishlist = false,
                        CoverImageUrl = "https://upload.wikimedia.org/wikipedia/en/4/4b/The_Velvet_Underground_and_Nico.jpg"
                    },
                    new VinylRecord
                    {
                        Id = 10,
                        Title = "Discovery",
                        Artist = "Daft Punk",
                        Genre = "Electronic",
                        ReleaseYear = 2001,
                        Format = "LP",
                        Label = "Virgin",
                        Price = 44.00m,
                        DateAdded = new DateTime(2024, 10, 1),
                        Condition = 9,
                        IsWishlist = false,
                        CoverImageUrl = "https://upload.wikimedia.org/wikipedia/en/2/27/Daft_Punk_-_Discovery.png"
                    }
                );
            });
        }
    }
}