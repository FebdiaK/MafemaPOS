using MafemaPOS.Domain.Enums;

namespace MafemaPOS.Application.Sales;

public class SalePaymentDto
{
    public PaymentMethod Method { get; set; }
    public decimal Amount { get; set; }
}