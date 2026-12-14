namespace MafemaPOS.Application.Products;

public class ProductFormDto
{
    public string Name { get; set; } = string.Empty;

    public string? Barcode { get; set; }

    public decimal CostPrice { get; set; }

    public decimal SalePrice { get; set; }

    public decimal Stock { get; set; }

    public decimal MinimumStock { get; set; }
    public int? CategoryId { get; set; }
}