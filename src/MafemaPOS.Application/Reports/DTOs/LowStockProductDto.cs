namespace MafemaPOS.Application.Reports.DTOs;

public class LowStockProductDto
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public decimal Stock { get; set; }

    public decimal MinimumStock { get; set; }

    public string? CategoryName { get; set; }
}