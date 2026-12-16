namespace MafemaPOS.Application.Categories;

public class CategoryFormDto
{
    public string Name { get; set; } = string.Empty;

    public int? ParentCategoryId { get; set; }
}