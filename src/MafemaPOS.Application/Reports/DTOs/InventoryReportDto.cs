namespace MafemaPOS.Application.Reports.DTOs;

public class InventoryReportDto
{
    public int ActiveProductCount { get; set; }

    public int LowStockProductCount { get; set; }

    public decimal TotalStockQuantity { get; set; }

    public decimal TotalInventoryValue { get; set; }

    public IReadOnlyList<LowStockProductDto> LowStockProducts
    { get; set; } = [];

    public IReadOnlyList<InventoryValuationDto> InventoryValuation
    { get; set; } = [];

    public IReadOnlyList<ProductMarginDto> BestMarginProducts
    { get; set; } = [];
}