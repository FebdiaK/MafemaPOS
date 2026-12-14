using MafemaPOS.Domain.Enums;

namespace MafemaPOS.Domain.Entities;

public class SalePayment
{
    public int Id { get; set; }

    public int SaleId { get; set; }

    public Sale? Sale { get; set; }

    public PaymentMethod Method { get; set; }

    public decimal Amount { get; set; }
}