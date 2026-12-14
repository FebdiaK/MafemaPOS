namespace MafemaPOS.Domain.Entities;

public class SaleDetail
{
    public int Id { get; set; }

    public int SaleId { get; set; }

    public Sale? Sale { get; set; }

    public int ProductId { get; set; }

    public Product? Product { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public decimal Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal UnitCostPrice { get; set; }

    public decimal Subtotal { get; set; }

    public ICollection<SaleDetailAllocation> Allocations { get; set; }
        = new List<SaleDetailAllocation>();

}