using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PointOfSaleSystem.Data;
using PointOfSaleSystem.Models;
using PointOfSaleSystem.Services;

namespace PointOfSaleSystem.Controllers;

public class PosController(PosDbContext db, SalesService salesService) : Controller
{
    public async Task<IActionResult> Index()
    {
        var products = await db.Products.OrderBy(p => p.Name).ToListAsync();
        return View(products);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout([FromBody] CheckoutRequest request)
    {
        try
        {
            var sale = await salesService.CheckoutAsync(request);
            return Ok(new { success = true, saleId = sale.Id, receiptNumber = sale.ReceiptNumber });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { success = false, message = ex.Message });
        }
    }

    public async Task<IActionResult> Receipt(int id)
    {
        var sale = await db.Sales.Include(s => s.Items).FirstOrDefaultAsync(s => s.Id == id);
        return sale is null ? NotFound() : View(sale);
    }
}
