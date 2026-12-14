
namespace MafemaPOS.Application.PurchasePayments;

public class PurchasePaymentPurchaseDto
{
    public int PurchaseId { get; set; }

    public string SupplierName { get; set; } = string.Empty;

    public DateTime ReceivedAt { get; set; }

    public decimal Total { get; set; }

    public decimal Paid { get; set; }

    public decimal Balance { get; set; }

    public IReadOnlyList<PurchasePaymentDto> Payments { get; set; }
        = new List<PurchasePaymentDto>();
}
