using MafemaPOS.Domain.Enums;

namespace MafemaPOS.Application.Sales;

public class SaleDto
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public decimal Total { get; set; }
    public SaleStatus Status { get; set; }

    public IReadOnlyList<SaleDetailDto> Details { get; set; }
        = new List<SaleDetailDto>();

    public IReadOnlyList<SalePaymentDto> Payments { get; set; }
        = new List<SalePaymentDto>();
    public decimal TotalQuantity =>
        Details.Sum(d => d.Quantity);

    public decimal TotalCost =>
        Details.Sum(d => d.TotalCost);

    public decimal GrossProfit =>
        Details.Sum(d => d.GrossProfit);
}