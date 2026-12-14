using MafemaPOS.Application.Reports.DTOs;

namespace MafemaPOS.Application.Reports.Interfaces;

public interface IReportRepository
{
    Task<FinancialSummaryDto> GetFinancialSummaryAsync(
        DateTime fromDate,
        DateTime to,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<SalesByDayDto>> GetSalesByDayAsync(
        DateTime fromDate,
        DateTime to,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PaymentMethodSummaryDto>> GetPaymentSummaryAsync(
        DateTime fromDate,
        DateTime to,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ProductPerformanceDto>> GetProductPerformanceAsync(
        DateTime fromDate,
        DateTime to,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CashMovementCategorySummaryDto>>
    GetExpensesByCategoryAsync(
        DateTime fromDate,
        DateTime toDate,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CashMovementTypeSummaryDto>>
        GetCashMovementTypeSummaryAsync(
            DateTime fromDate,
            DateTime toDate,
            CancellationToken cancellationToken = default);

    Task<IReadOnlyList<SupplierPaymentSummaryDto>>
        GetSupplierPaymentSummaryAsync(
            DateTime fromDate,
            DateTime toDate,
            CancellationToken cancellationToken = default);

    Task<IReadOnlyList<LowStockProductDto>>
    GetLowStockProductsAsync(
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<InventoryValuationDto>>
        GetInventoryValuationAsync(
            CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ProductMarginDto>>
        GetProductMarginsAsync(
            CancellationToken cancellationToken = default);
}
