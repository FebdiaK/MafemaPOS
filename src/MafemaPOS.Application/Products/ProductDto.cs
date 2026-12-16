namespace MafemaPOS.Application.Products;

public class ProductDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Barcode { get; set; }

    public decimal CostPrice { get; set; }

    public decimal SalePrice { get; set; }

    public decimal EstimatedUnitProfit => SalePrice - CostPrice;

    public decimal EstimatedMarginPercentage =>
    SalePrice > 0
        ? (EstimatedUnitProfit / SalePrice) * 100
        : 0;
    public decimal Stock { get; set; }

    public decimal MinimumStock { get; set; }
    public bool IsLowStock => Stock > 0 && Stock <= MinimumStock;

    public bool IsActive { get; set; }

    public int? CategoryId { get; set; }

    public string? CategoryName { get; set; }
}