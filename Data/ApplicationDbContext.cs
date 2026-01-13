using Microsoft.EntityFrameworkCore;
using CQRSDemo.Models;

namespace CQRSDemo.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
        : base(options)
    {
    }

    public DbSet<Product> Products { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Seed Data - ডেমোর জন্য কিছু প্রোডাক্ট
        modelBuilder.Entity<Product>().HasData(
            new Product 
            { 
                Id = 1, 
                Name = "ল্যাপটপ", 
                Description = "হাই পারফরম্যান্স ল্যাপটপ", 
                Price = 75000, 
                Stock = 50,
                CreatedAt = DateTime.UtcNow
            },
            new Product 
            { 
                Id = 2, 
                Name = "মোবাইল ফোন", 
                Description = "স্মার্টফোন ৫জি সাপোর্ট", 
                Price = 35000, 
                Stock = 100,
                CreatedAt = DateTime.UtcNow
            },
            new Product 
            { 
                Id = 3, 
                Name = "হেডফোন", 
                Description = "ওয়্যারলেস ব্লুটুথ হেডফোন", 
                Price = 5000, 
                Stock = 200,
                CreatedAt = DateTime.UtcNow
            }
        );
    }
}
