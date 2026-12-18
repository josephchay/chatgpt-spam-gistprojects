using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PointOfSaleSystem.Data;

namespace PointOfSaleSystem.Controllers;

public class DashboardController(PosDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        ViewBag.ProductCount = await db.Products.CountAsync();
        ViewBag.LowStockCount = await db.Products.CountAsync(p => p.StockQuantity <= p.LowStockThreshold);
        var todayTotals = await db.Sales
            .Where(s => s.SoldAt >= DateTime.UtcNow.Date)
            .Select(s => s.Total)
            .ToListAsync();
        ViewBag.SalesToday = todayTotals.Sum();
        ViewBag.TransactionCount = await db.Sales.CountAsync(s => s.SoldAt >= DateTime.UtcNow.Date);
        ViewBag.RecentSales = await db.Sales.OrderByDescending(s => s.SoldAt).Take(8).ToListAsync();
        ViewBag.LowStockProducts = await db.Products
            .Where(p => p.StockQuantity <= p.LowStockThreshold)
            .OrderBy(p => p.StockQuantity).Take(8).ToListAsync();
        return View();
    }
}
