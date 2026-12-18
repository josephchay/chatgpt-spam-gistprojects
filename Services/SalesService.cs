using Microsoft.EntityFrameworkCore;
using PointOfSaleSystem.Data;
using PointOfSaleSystem.Models;

namespace PointOfSaleSystem.Services;

public class SalesService(PosDbContext db)
{
    // The server retrieves prices from the database; browser-submitted prices are never trusted.
    public async Task<Sale> CheckoutAsync(CheckoutRequest request)
    {
        if (request.Items.Count == 0)
            throw new InvalidOperationException("Your cart is empty.");

        if (request.Items.Any(x => x.Quantity <= 0))
            throw new InvalidOperationException("Every item must have a positive quantity.");

        var quantities = request.Items
            .GroupBy(x => x.ProductId)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.Quantity));

        await using var transaction = await db.Database.BeginTransactionAsync();

        var products = await db.Products
            .Where(p => quantities.Keys.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id);

        if (products.Count != quantities.Count)
            throw new InvalidOperationException("One or more products could not be found.");

        foreach (var (productId, quantity) in quantities)
        {
            var product = products[productId];
            if (product.StockQuantity < quantity)
                throw new InvalidOperationException($"Not enough stock for {product.Name}. Available: {product.StockQuantity}.");
        }

        var items = quantities.Select(pair =>
        {
            var product = products[pair.Key];
            return new SaleItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                SKU = product.SKU,
                Quantity = pair.Value,
                UnitPrice = product.Price,
                LineTotal = product.Price * pair.Value
            };
        }).ToList();

        var subtotal = items.Sum(i => i.LineTotal);
        const decimal taxRate = 0m; // Configure your local tax rules here.
        var tax = Math.Round(subtotal * taxRate, 2);
        var total = subtotal + tax;

        if (request.CashReceived < total)
            throw new InvalidOperationException("Cash received is less than the amount due.");

        foreach (var (productId, quantity) in quantities)
            products[productId].StockQuantity -= quantity;

        var sale = new Sale
        {
            ReceiptNumber = $"POS-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}",
            SoldAt = DateTime.UtcNow,
            Subtotal = subtotal,
            Tax = tax,
            Total = total,
            CashReceived = request.CashReceived,
            ChangeDue = request.CashReceived - total,
            Items = items
        };

        db.Sales.Add(sale);
        await db.SaveChangesAsync();
        await transaction.CommitAsync();

        return sale;
    }
}
