
namespace MafemaPOS.Domain.Entities;

public class Purchase
{
    public int Id { get; set; }

    public int SupplierId { get; set; }

    public Supplier? Supplier { get; set; }

    public DateTime ReceivedAt { get; set; }

    public decimal Total { get; set; }

    public string? Notes { get; set; }

    public ICollection<PurchaseDetail> Details { get; set; }
        = new List<PurchaseDetail>();
    public ICollection<PurchasePayment> Payments { get; set; }
        = new List<PurchasePayment>();

}
