using System.ComponentModel.DataAnnotations;

namespace PointOfSaleSystem.Models;

public class Product
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = "";

    [Required, StringLength(40)]
    public string SKU { get; set; } = "";

    [Range(0.01, 1000000)]
    public decimal Price { get; set; }

    [Range(0, 1000000)]
    public int StockQuantity { get; set; }

    [Range(0, 1000000)]
    public int LowStockThreshold { get; set; } = 5;

    [StringLength(60)]
    public string Category { get; set; } = "General";
}
