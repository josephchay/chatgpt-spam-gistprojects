using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PointOfSaleSystem.Data;

namespace PointOfSaleSystem.Controllers;

public class SalesController(PosDbContext db) : Controller
{
    public async Task<IActionResult> Index(DateTime? from, DateTime? to)
    {
        var query = db.Sales.AsQueryable();
        if (from.HasValue) query = query.Where(s => s.SoldAt >= from.Value.Date);
        if (to.HasValue) query = query.Where(s => s.SoldAt < to.Value.Date.AddDays(1));
        ViewBag.From = from?.ToString("yyyy-MM-dd");
        ViewBag.To = to?.ToString("yyyy-MM-dd");
        return View(await query.OrderByDescending(s => s.SoldAt).ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var sale = await db.Sales.Include(s => s.Items).FirstOrDefaultAsync(s => s.Id == id);
        return sale is null ? NotFound() : View(sale);
    }
}
