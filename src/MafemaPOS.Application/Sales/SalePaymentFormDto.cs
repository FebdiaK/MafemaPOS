using MafemaPOS.Domain.Enums;

namespace MafemaPOS.Application.Sales;

public class SalePaymentFormDto
{
    public PaymentMethod Method { get; set; }
    public decimal Amount { get; set; }
}