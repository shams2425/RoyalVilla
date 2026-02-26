using Microsoft.EntityFrameworkCore;
using RoyalVilla_API.Models;

namespace RoyalVilla_API.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> option) : DbContext(option)
{
    public DbSet<Villa> Villa { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        List<Villa> villaData = new List<Villa>()
        {
            new Villa
            {
                Id = 1,
                Name = "Royal Villa",
                Details = "Luxury villa with swimming pool and garden view.",
                Rate = 5500,
                Sqft = 1200,
                Occupancy = 6,
                ImageUrl = "https://example.com/images/villa1.jpg",
                CreatedDate = new DateTime(2025, 01, 10),
                Updateddate = new DateTime(2025, 02, 05)
            },

            new Villa
            {
                Id = 2,
                Name = "Ocean View Resort",
                Details = "Resort near beach with sea-facing rooms.",
                Rate = 7000,
                Sqft = 1500,
                Occupancy = 4,
                ImageUrl = "https://example.com/images/villa2.jpg",
                CreatedDate = new DateTime(2025, 03, 15),
                Updateddate = new DateTime(2025, 04, 20)
            },

            new Villa
            {
                Id = 3,
                Name = "Mountain Stay",
                Details = "Peaceful stay in the mountains with fresh air.",
                Rate = 4500,
                Sqft = 1000,
                Occupancy = 5,
                ImageUrl = "https://example.com/images/villa3.jpg",
                CreatedDate = new DateTime(2025, 05, 01),
                Updateddate = new DateTime(2025, 06, 10)
            },

            new Villa
            {
                Id = 4,
                Name = "City Premium Room",
                Details = "Modern premium room in the heart of the city.",
                Rate = 3000,
                Sqft = 800,
                Occupancy = 2,
                ImageUrl = "https://example.com/images/villa4.jpg",
                CreatedDate = new DateTime(2025, 07, 12),
                Updateddate = new DateTime(2025, 08, 18)
            },

            new Villa
            {
                Id = 5,
                Name = "Budget Family Suite",
                Details = "Affordable suite for family with basic facilities.",
                Rate = 2000,
                Sqft = 900,
                Occupancy = 4,
                ImageUrl = "https://example.com/images/villa5.jpg",
                CreatedDate = new DateTime(2025, 09, 05),
                Updateddate = new DateTime(2025, 10, 25)

            }
        };
        modelBuilder.Entity<Villa>().HasData(villaData);
    }


}