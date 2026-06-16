using FlowerStore.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FlowerStore.Data;

public class FlowerDbContext : IdentityDbContext<IdentityUser>
{
    public FlowerDbContext(DbContextOptions<FlowerDbContext> options)
        : base(options)
    {
    }

    public DbSet<Flower> Flowers => Set<Flower>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Purchase> Purchases => Set<Purchase>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Roses" },
            new Category { Id = 2, Name = "Bouquets" },
            new Category { Id = 3, Name = "Indoor Plants" }
        );

        modelBuilder.Entity<Flower>().HasData(
            new Flower { Id = 1, CategoryId = 1, Name = "Red Roses", Price = 45.00m, Description = "Classic deep red roses." },
            new Flower { Id = 2, CategoryId = 2, Name = "White Lilies", Price = 60.00m, Description = "Elegant white bouquet." },
            new Flower { Id = 3, CategoryId = 2, Name = "Sweet Tulips", Price = 35.00m, Description = "Spring fresh tulips." },
            new Flower { Id = 4, CategoryId = 3, Name = "Orchid Pot", Price = 120.00m, Description = "Beautiful tropical orchid." }
        );
    }
}
