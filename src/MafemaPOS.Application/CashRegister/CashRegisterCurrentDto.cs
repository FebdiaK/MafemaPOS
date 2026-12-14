
namespace MafemaPOS.Application.CashRegister;

public class CashRegisterCurrentDto
{
    public int Id { get; set; }

    public DateTime OpenedAt { get; set; }

    public decimal OpeningCash { get; set; }

    public decimal CashSales { get; set; }

    public decimal OtherIncome { get; set; }

    public decimal Expenses { get; set; }

    public decimal SupplierPayments { get; set; }

    public decimal Withdrawals { get; set; }

    public decimal ExpectedCash =>
        OpeningCash +
        CashSales +
        OtherIncome -
        Expenses -
        SupplierPayments -
        Withdrawals;
}
