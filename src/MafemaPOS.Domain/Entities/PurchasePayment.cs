
using MafemaPOS.Domain.Enums;

namespace MafemaPOS.Domain.Entities;

public class PurchasePayment
{
    public int Id { get; set; }

    public int PurchaseId { get; set; }

    public Purchase? Purchase { get; set; }

    public DateTime PaidAt { get; set; }

    public decimal Amount { get; set; }

    public PaymentMethod PaymentMethod { get; set; }

    public string? Notes { get; set; }
}
