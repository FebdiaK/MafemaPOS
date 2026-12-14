
namespace MafemaPOS.Application.PurchasePayments;

public class PurchasePaymentDto
{
    public int Id { get; set; }

    public DateTime PaidAt { get; set; }

    public decimal Amount { get; set; }

    public string PaymentMethod { get; set; } = string.Empty;

    public string? Notes { get; set; }
}
