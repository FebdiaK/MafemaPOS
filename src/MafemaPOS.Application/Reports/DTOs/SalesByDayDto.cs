
namespace MafemaPOS.Application.Reports.DTOs;

public class SalesByDayDto
{
    public DateTime Date { get; set; }

    public decimal TotalSales { get; set; }

    public int SalesCount { get; set; }
}
