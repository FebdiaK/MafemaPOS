namespace MafemaPOS.Application.Reports.DTOs;

public class MovementsReportDto
{
    public DateTime From { get; set; }

    public DateTime To { get; set; }

    public decimal TotalExpenses { get; set; }

    public int ExpenseCount { get; set; }

    public IReadOnlyList<CashMovementCategorySummaryDto> ExpensesByCategory
    { get; set; } = [];

    public decimal OtherIncome { get; set; }

    public int OtherIncomeCount { get; set; }

    public decimal Withdrawals { get; set; }

    public int WithdrawalCount { get; set; }

    public decimal SupplierPayments { get; set; }

    public int SupplierPaymentCount { get; set; }

    public IReadOnlyList<SupplierPaymentSummaryDto> SupplierPaymentsByMethod
    { get; set; } = [];
}