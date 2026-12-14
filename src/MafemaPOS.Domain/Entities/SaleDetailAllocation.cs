
namespace MafemaPOS.Domain.Entities;

public class SaleDetailAllocation
{
    public int Id { get; set; }

    public int SaleDetailId { get; set; }
    public SaleDetail? SaleDetail { get; set; }

    public int InventoryLayerId { get; set; }
    public InventoryLayer? InventoryLayer { get; set; }

    public decimal Quantity { get; set; }

    public decimal UnitCostPrice { get; set; }
}
