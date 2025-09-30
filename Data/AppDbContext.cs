using ClothingStore.API.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace ClothingStore.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Product> Products => Set<Product>();
        public DbSet<Category> Categories => Set<Category>();
    }
}
