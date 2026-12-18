namespace MafemaPOS.Application.Sales;

public class SaleDetailDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal UnitCostPrice { get; set; }
    public decimal Subtotal { get; set; }
    public decimal UnitGrossProfit =>
        decimal.Round(
            UnitPrice - UnitCostPrice,
            2,
            MidpointRounding.AwayFromZero);

    public decimal TotalCost =>
        decimal.Round(
            Quantity * UnitCostPrice,
            2,
            MidpointRounding.AwayFromZero);

    public decimal GrossProfit =>
        Subtotal - TotalCost;
}