using MafemaPOS.Application.Reports.DTOs;
using MafemaPOS.Application.Reports.Interfaces;
using MafemaPOS.Domain.Enums;

namespace MafemaPOS.Application.Reports;

public class ReportService : IReportService
{
    private readonly IReportRepository _reportRepository;

    public ReportService(IReportRepository reportRepository)
    {
        _reportRepository = reportRepository;
    }

    public async Task<FinancialSummaryDto> GetFinancialSummaryAsync(
        DateTime from,
        DateTime to,
        CancellationToken cancellationToken = default)
    {
        var (startDate, endDate) = ValidateDateRange(from, to);

        return await _reportRepository.GetFinancialSummaryAsync(
            startDate,
            endDate,
            cancellationToken);
    }

    public async Task<SalesReportDto> GetSalesReportAsync(
        DateTime from,
        DateTime to,
        CancellationToken cancellationToken = default)
    {
        var (startDate, endDate) = ValidateDateRange(from, to);

        var salesByDay = await _reportRepository.GetSalesByDayAsync(
            startDate,
            endDate,
            cancellationToken);

        var paymentSummary = await _reportRepository.GetPaymentSummaryAsync(
            startDate,
            endDate,
            cancellationToken);

        var productPerformance = await _reportRepository.GetProductPerformanceAsync(
            startDate,
            endDate,
            cancellationToken);

        var totalSales = salesByDay.Sum(x => x.TotalSales);
        var salesCount = salesByDay.Sum(x => x.SalesCount);

        var topProducts = productPerformance
            .OrderByDescending(x => x.QuantitySold)
            .ThenByDescending(x => x.Revenue)
            .Take(10)
            .ToList();

        var mostProfitableProducts = productPerformance
            .OrderByDescending(x => x.GrossProfit)
            .ThenByDescending(x => x.Revenue)
            .Take(10)
            .ToList();

        return new SalesReportDto
        {
            From = startDate,
            To = endDate,

            TotalSales = totalSales,
            SalesCount = salesCount,

            SalesByDay = salesByDay,
            PaymentMethods = paymentSummary,

            TopProducts = topProducts,
            MostProfitableProducts = mostProfitableProducts
        };
    }

    private static (DateTime StartDate, DateTime EndDate) ValidateDateRange(
        DateTime from,
        DateTime to)
    {
        if (from == default)
            throw new ArgumentException(
                "La fecha inicial es obligatoria.",
                nameof(from));

        if (to == default)
            throw new ArgumentException(
                "La fecha final es obligatoria.",
                nameof(to));

        var startDate = from.Date;
        var endDate = to.Date;

        if (startDate > endDate)
            throw new ArgumentException(
                "La fecha inicial no puede ser posterior a la fecha final.");

        return (startDate, endDate);
    }

    public async Task<MovementsReportDto> GetMovementsReportAsync(
    DateTime fromDate,
    DateTime toDate,
    CancellationToken cancellationToken = default)
    {
        if (fromDate.Date > toDate.Date)
            throw new ArgumentException(
                "La fecha inicial no puede ser posterior a la fecha final.");

        fromDate = fromDate.Date;
        toDate = toDate.Date;

        var expensesByCategory =
            await _reportRepository.GetExpensesByCategoryAsync(
                fromDate,
                toDate,
                cancellationToken);

        var cashMovementSummary =
            await _reportRepository.GetCashMovementTypeSummaryAsync(
                fromDate,
                toDate,
                cancellationToken);

        var supplierPaymentsByMethod =
            await _reportRepository.GetSupplierPaymentSummaryAsync(
                fromDate,
                toDate,
                cancellationToken);

        var otherIncome = cashMovementSummary.FirstOrDefault(
            item => item.Type == CashMovementType.OtherIncome);

        var withdrawals = cashMovementSummary.FirstOrDefault(
            item => item.Type == CashMovementType.Withdrawal);

        return new MovementsReportDto
        {
            From = fromDate,
            To = toDate,

            TotalExpenses = expensesByCategory.Sum(
                item => item.TotalAmount),

            ExpenseCount = expensesByCategory.Sum(
                item => item.MovementCount),

            ExpensesByCategory = expensesByCategory,

            OtherIncome = otherIncome?.TotalAmount ?? 0m,
            OtherIncomeCount = otherIncome?.MovementCount ?? 0,

            Withdrawals = withdrawals?.TotalAmount ?? 0m,
            WithdrawalCount = withdrawals?.MovementCount ?? 0,

            SupplierPayments = supplierPaymentsByMethod.Sum(
                item => item.TotalAmount),

            SupplierPaymentCount = supplierPaymentsByMethod.Sum(
                item => item.PaymentCount),

            SupplierPaymentsByMethod = supplierPaymentsByMethod
        };
    }
    public async Task<InventoryReportDto> GetInventoryReportAsync(
    CancellationToken cancellationToken = default)
    {
        var lowStockProducts =
            await _reportRepository.GetLowStockProductsAsync(
                cancellationToken);

        var inventoryValuation =
            await _reportRepository.GetInventoryValuationAsync(
                cancellationToken);

        var productMargins =
            await _reportRepository.GetProductMarginsAsync(
                cancellationToken);

        return new InventoryReportDto
        {
            ActiveProductCount =
                productMargins.Count,

            LowStockProductCount =
                lowStockProducts.Count,

            TotalStockQuantity =
                inventoryValuation.Sum(item => item.StockQuantity),

            TotalInventoryValue =
                inventoryValuation.Sum(item => item.InventoryValue),

            LowStockProducts =
                lowStockProducts,

            InventoryValuation =
                inventoryValuation,

            BestMarginProducts =
                productMargins
                    .Take(10)
                    .ToList()
        };
    }
}
