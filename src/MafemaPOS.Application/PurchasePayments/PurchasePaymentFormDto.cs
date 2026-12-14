
using MafemaPOS.Domain.Enums;

namespace MafemaPOS.Application.PurchasePayments;

public class PurchasePaymentFormDto
{
    public int PurchaseId { get; set; }

    public DateTime PaidAt { get; set; }

    public decimal Amount { get; set; }

    public PaymentMethod PaymentMethod { get; set; }

    public string? Notes { get; set; }
}
