
namespace MafemaPOS.Application.CashRegister;

public class CashRegisterCashFlowDto
{
    public decimal CashSales { get; set; }

    public decimal OtherIncome { get; set; }

    public decimal Expenses { get; set; }

    public decimal SupplierPayments { get; set; }

    public decimal Withdrawals { get; set; }

    public decimal NetMovement =>
        CashSales +
        OtherIncome -
        Expenses -
        SupplierPayments -
        Withdrawals;
}
