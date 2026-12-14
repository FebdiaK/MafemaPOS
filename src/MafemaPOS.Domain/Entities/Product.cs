namespace MafemaPOS.Domain.Entities;

public class Product
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Barcode { get; set; }

    public decimal CostPrice { get; set; }

    public decimal SalePrice { get; set; }

    public decimal Stock { get; set; }

    public decimal MinimumStock { get; set; }

    public bool IsActive { get; set; } = true;

    public int? CategoryId { get; set; }

    public Category? Category { get; set; }
    public ICollection<InventoryLayer> InventoryLayers { get; set; }
        = new List<InventoryLayer>();

}