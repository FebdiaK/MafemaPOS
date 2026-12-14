namespace MafemaPOS.Application.Reports.DTOs;

public class InventoryValuationDto
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public decimal StockQuantity { get; set; }

    public decimal InventoryValue { get; set; }
}