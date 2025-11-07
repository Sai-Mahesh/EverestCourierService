using Microsoft.EntityFrameworkCore;
using EverestCourierService.Models;

namespace EverestCourierService.Data
{
    public class CourierDbContext : DbContext
    {
        public CourierDbContext(DbContextOptions<CourierDbContext> options)
            : base(options)
        {
        }

        public DbSet<Offer> Offers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Offer>(entity =>
            {
                entity.HasKey(e => e.Code);
                entity.Property(e => e.Code).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.HasIndex(e => e.IsActive);
            });

            // Seed data
            modelBuilder.Entity<Offer>().HasData(
                new Offer
                {
                    Code = "OFR001",
                    DiscountPercentage = 10,
                    MinWeight = 70,
                    MaxWeight = 200,
                    MinDistance = 0,
                    MaxDistance = 200,
                    IsActive = true,
                    Description = "10% discount for heavy packages",
                    CreatedAt = new DateTime(2025, 1, 1)
                },
                new Offer
                {
                    Code = "OFR002",
                    DiscountPercentage = 7,
                    MinWeight = 100,
                    MaxWeight = 250,
                    MinDistance = 50,
                    MaxDistance = 150,
                    IsActive = true,
                    Description = "7% discount for medium distance",
                    CreatedAt = new DateTime(2025, 1, 1)
                },
                new Offer
                {
                    Code = "OFR003",
                    DiscountPercentage = 5,
                    MinWeight = 10,
                    MaxWeight = 150,
                    MinDistance = 50,
                    MaxDistance = 250,
                    IsActive = true,
                    Description = "5% discount for light packages",
                    CreatedAt = new DateTime(2025, 1, 1)
                }
            );
        }
    }
}
