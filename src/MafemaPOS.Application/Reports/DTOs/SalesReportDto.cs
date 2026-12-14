
namespace MafemaPOS.Application.Reports.DTOs;

public class SalesReportDto
{
    public DateTime From { get; set; }

    public DateTime To { get; set; }

    public decimal TotalSales { get; set; }

    public int SalesCount { get; set; }

    public decimal AverageTicket =>
        SalesCount > 0
            ? TotalSales / SalesCount
            : 0m;

    public IReadOnlyList<SalesByDayDto> SalesByDay { get; set; }
        = Array.Empty<SalesByDayDto>();

    public IReadOnlyList<PaymentMethodSummaryDto> PaymentMethods { get; set; }
        = Array.Empty<PaymentMethodSummaryDto>();

    public IReadOnlyList<ProductPerformanceDto> TopProducts { get; set; }
        = Array.Empty<ProductPerformanceDto>();

    public IReadOnlyList<ProductPerformanceDto> MostProfitableProducts { get; set; }
        = Array.Empty<ProductPerformanceDto>();
}
