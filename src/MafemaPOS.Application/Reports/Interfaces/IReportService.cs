
using MafemaPOS.Application.Reports.DTOs;

namespace MafemaPOS.Application.Reports.Interfaces;

public interface IReportService
{
    Task<FinancialSummaryDto> GetFinancialSummaryAsync(
        DateTime from,
        DateTime to,
        CancellationToken cancellationToken = default);

    Task<SalesReportDto> GetSalesReportAsync(
        DateTime from,
        DateTime to,
        CancellationToken cancellationToken = default);

    Task<MovementsReportDto> GetMovementsReportAsync(
    DateTime fromDate,
    DateTime toDate,
    CancellationToken cancellationToken = default);

    Task<InventoryReportDto> GetInventoryReportAsync(
    CancellationToken cancellationToken = default);
}
