
namespace MafemaPOS.Domain.Entities;

public class PurchaseDetail
{
    public int Id { get; set; }

    public int PurchaseId { get; set; }

    public Purchase? Purchase { get; set; }

    public int ProductId { get; set; }

    public Product? Product { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public decimal Quantity { get; set; }

    public decimal UnitCostPrice { get; set; }

    public decimal Subtotal { get; set; }
    public InventoryLayer? InventoryLayer { get; set; }

}
