using Microsoft.EntityFrameworkCore;
using PointOfSaleSystem.Models;

namespace PointOfSaleSystem.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(PosDbContext db)
    {
        if (await db.Products.AnyAsync()) return;

        db.Products.AddRange(
            new Product { Name = "Mineral Water 500ml", SKU = "DRK001", Price = 1.50m, StockQuantity = 80, Category = "Drinks" },
            new Product { Name = "Orange Juice", SKU = "DRK002", Price = 3.20m, StockQuantity = 35, Category = "Drinks" },
            new Product { Name = "Potato Chips", SKU = "SNK001", Price = 2.80m, StockQuantity = 45, Category = "Snacks" },
            new Product { Name = "Chocolate Bar", SKU = "SNK002", Price = 2.00m, StockQuantity = 4, Category = "Snacks" },
            new Product { Name = "Notebook", SKU = "STN001", Price = 4.50m, StockQuantity = 25, Category = "Stationery" },
            new Product { Name = "Ballpoint Pen", SKU = "STN002", Price = 1.20m, StockQuantity = 100, Category = "Stationery" }
        );

        await db.SaveChangesAsync();
    }
}
