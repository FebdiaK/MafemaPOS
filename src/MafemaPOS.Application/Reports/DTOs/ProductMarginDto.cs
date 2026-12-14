namespace MafemaPOS.Application.Reports.DTOs;

public class ProductMarginDto
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public decimal CostPrice { get; set; }

    public decimal SalePrice { get; set; }

    public decimal GrossMargin { get; set; }

    public decimal GrossMarginPercentage { get; set; }
}