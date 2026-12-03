using Microsoft.EntityFrameworkCore;
using Tutorial.Models;

namespace Tutorial.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Fresh Meat" },
            new Category { Id = 2, Name = "Vegetables" },
            new Category { Id = 3, Name = "Fruit & Nut Gifts" },
            new Category { Id = 4, Name = "Fresh Berries" },
            new Category { Id = 5, Name = "Ocean Foods" },
            new Category { Id = 6, Name = "Butter & Eggs" },
            new Category { Id = 7, Name = "Fastfood" },
            new Category { Id = 8, Name = "Fresh Onion" }
        );

        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Crab Pool Security", Price = 30.00m, Image = "img/featured/feature-1.jpg", CategoryId = 1 },
            new Product { Id = 2, Name = "Crab Pool Security", Price = 30.00m, Image = "img/featured/feature-2.jpg", CategoryId = 2 },
            new Product { Id = 3, Name = "Crab Pool Security", Price = 30.00m, Image = "img/featured/feature-3.jpg", CategoryId = 3 },
            new Product { Id = 4, Name = "Crab Pool Security", Price = 30.00m, Image = "img/featured/feature-4.jpg", CategoryId = 4 },
            new Product { Id = 5, Name = "Crab Pool Security", Price = 30.00m, Image = "img/featured/feature-5.jpg", CategoryId = 1 },
            new Product { Id = 6, Name = "Crab Pool Security", Price = 30.00m, Image = "img/featured/feature-6.jpg", CategoryId = 2 },
            new Product { Id = 7, Name = "Crab Pool Security", Price = 30.00m, Image = "img/featured/feature-7.jpg", CategoryId = 3 },
            new Product { Id = 8, Name = "Crab Pool Security", Price = 30.00m, Image = "img/featured/feature-8.jpg", CategoryId = 4 }
        );
    }
}
