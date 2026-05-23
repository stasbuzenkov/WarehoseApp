using Microsoft.EntityFrameworkCore;
using WarehouseApp.Models;
using System.Linq;

namespace WarehouseApp.Data
{
    public class WarehouseContext : DbContext
    {
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<StockMovement> StockMovements { get; set; } 

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=warehouse.db");
        }

        public void Initialize()
        {
            Database.EnsureCreated();
            if (!Categories.Any())
            {
                Categories.Add(new Category { Name = "Общее" });
                SaveChanges();
            }
        }
    }
}