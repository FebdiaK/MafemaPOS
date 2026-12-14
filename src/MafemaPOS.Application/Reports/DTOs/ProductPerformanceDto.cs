
namespace MafemaPOS.Application.Reports.DTOs;

public class ProductPerformanceDto
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public decimal QuantitySold { get; set; }

    public decimal Revenue { get; set; }

    public decimal CostOfGoodsSold { get; set; }

    public decimal GrossProfit =>
        Revenue - CostOfGoodsSold;
}
