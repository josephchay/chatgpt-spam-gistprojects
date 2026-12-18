using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PointOfSaleSystem.Data;
using PointOfSaleSystem.Models;

namespace PointOfSaleSystem.Controllers;

public class ProductsController(PosDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? search)
    {
        var query = db.Products.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(p => p.Name.Contains(search) || p.SKU.Contains(search) || p.Category.Contains(search));

        ViewBag.Search = search;
        return View(await query.OrderBy(p => p.Name).ToListAsync());
    }

    public IActionResult Create() => View(new Product());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Product product)
    {
        if (!ModelState.IsValid) return View(product);
        db.Products.Add(product);
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(nameof(product.SKU), "That SKU is already in use.");
            return View(product);
        }
        TempData["Success"] = "Product created.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var product = await db.Products.FindAsync(id);
        return product is null ? NotFound() : View(product);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Product product)
    {
        if (id != product.Id) return BadRequest();
        if (!ModelState.IsValid) return View(product);
        db.Entry(product).State = EntityState.Modified;
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(nameof(product.SKU), "That SKU is already in use.");
            return View(product);
        }
        TempData["Success"] = "Product updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await db.Products.FindAsync(id);
        if (product is not null)
        {
            var hasSales = await db.SaleItems.AnyAsync(i => i.ProductId == id);
            if (hasSales) TempData["Error"] = "This product has sales history and cannot be deleted.";
            else { db.Products.Remove(product); await db.SaveChangesAsync(); TempData["Success"] = "Product deleted."; }
        }
        return RedirectToAction(nameof(Index));
    }
}
