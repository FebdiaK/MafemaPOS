
namespace MafemaPOS.Domain.Entities;

public class InventoryLayer
{
    public int Id { get; set; }

    public int ProductId { get; set; }
    public Product? Product { get; set; }

    // Null cuando corresponde al stock inicial.
    public int? PurchaseDetailId { get; set; }

    public PurchaseDetail? PurchaseDetail { get; set; }

    public DateTime CreatedAt { get; set; }

    public decimal InitialQuantity { get; set; }

    public decimal RemainingQuantity { get; set; }

    public decimal UnitCostPrice { get; set; }
}
