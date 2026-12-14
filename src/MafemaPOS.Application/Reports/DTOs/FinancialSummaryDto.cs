
namespace MafemaPOS.Application.Reports.DTOs;

public class FinancialSummaryDto
{
    public DateTime From { get; set; }

    public DateTime To { get; set; }

    public decimal TotalSales { get; set; }

    public int SalesCount { get; set; }

    public decimal CashSales { get; set; }

    public decimal TransferSales { get; set; }

    public decimal OtherSales { get; set; }

    public decimal CostOfGoodsSold { get; set; }

    public decimal GrossProfit =>
        TotalSales - CostOfGoodsSold;

    public decimal OperatingExpenses { get; set; }

    public decimal OperatingResult =>
        GrossProfit - OperatingExpenses;

    public decimal OtherIncome { get; set; }

    public decimal Withdrawals { get; set; }

    public decimal SupplierPayments { get; set; }

    public decimal AverageTicket =>
        SalesCount > 0
            ? TotalSales / SalesCount
            : 0;
}
