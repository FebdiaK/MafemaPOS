namespace MafemaPOS.Domain.Entities;

public class Category
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    // Categoría padre
    public int? ParentCategoryId { get; set; }

    public Category? ParentCategory { get; set; }

    // Subcategorías
    public ICollection<Category> Subcategories { get; set; }
        = new List<Category>();

    public ICollection<Product> Products { get; set; }
        = new List<Product>();
}