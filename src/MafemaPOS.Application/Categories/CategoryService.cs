using MafemaPOS.Application.Interfaces;
using MafemaPOS.Domain.Entities;

namespace MafemaPOS.Application.Categories;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;

    public CategoryService(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task<IReadOnlyList<CategoryDto>> GetAllAsync(
        bool includeInactive = false,
        CancellationToken cancellationToken = default)
    {
        var categories = await _categoryRepository.GetAllAsync(
            includeInactive,
            cancellationToken);

        return categories.Select(c => new CategoryDto
        {
            Id = c.Id,
            Name = c.Name,
            IsActive = c.IsActive
        }).ToList();
    }

    public async Task CreateAsync(
        CategoryFormDto category,
        CancellationToken cancellationToken = default)
    {
        string normalizedName = NormalizeName(category.Name);

        ValidateName(normalizedName);

        bool nameExists = await _categoryRepository.NameExistsAsync(
            normalizedName,
            cancellationToken: cancellationToken);

        if (nameExists)
        {
            throw new InvalidOperationException(
                "Ya existe una categoría con ese nombre.");
        }

        var newCategory = new Category
        {
            Name = normalizedName,
            IsActive = true
        };

        await _categoryRepository.AddAsync(
            newCategory,
            cancellationToken);
    }

    public async Task UpdateAsync(
        int id,
        CategoryFormDto category,
        CancellationToken cancellationToken = default)
    {
        string normalizedName = NormalizeName(category.Name);

        ValidateName(normalizedName);

        var existingCategory = await _categoryRepository.GetByIdAsync(
            id,
            cancellationToken);

        if (existingCategory is null)
        {
            throw new InvalidOperationException(
                "La categoría que intentás modificar no existe.");
        }

        if (!existingCategory.IsActive)
        {
            throw new InvalidOperationException(
                "No se puede modificar una categoría inactiva.");
        }

        bool nameExists = await _categoryRepository.NameExistsAsync(
            normalizedName,
            excludedCategoryId: id,
            cancellationToken: cancellationToken);

        if (nameExists)
        {
            throw new InvalidOperationException(
                "Ya existe otra categoría con ese nombre.");
        }

        existingCategory.Name = normalizedName;

        await _categoryRepository.UpdateAsync(
            existingCategory,
            cancellationToken);
    }

    public async Task DeactivateAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var category = await _categoryRepository.GetByIdAsync(
            id,
            cancellationToken);

        if (category is null)
        {
            throw new InvalidOperationException(
                "La categoría que intentás desactivar no existe.");
        }

        if (!category.IsActive)
        {
            throw new InvalidOperationException(
                "La categoría ya se encuentra inactiva.");
        }

        category.IsActive = false;

        await _categoryRepository.UpdateAsync(
            category,
            cancellationToken);
    }

    private static string NormalizeName(string? name)
    {
        return name?.Trim() ?? string.Empty;
    }

    private static void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new InvalidOperationException(
                "El nombre de la categoría es obligatorio.");
        }

        if (name.Length > 100)
        {
            throw new InvalidOperationException(
                "El nombre de la categoría no puede superar los 100 caracteres.");
        }
    }
}