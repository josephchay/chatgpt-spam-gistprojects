namespace PointOfSaleSystem.Models;

public class CheckoutRequest
{
    public decimal CashReceived { get; set; }
    public List<CheckoutLine> Items { get; set; } = [];
}

public class CheckoutLine
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}
