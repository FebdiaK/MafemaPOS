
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

        return categories
            .Select(c => new CategoryDto
            {
                Id = c.Id,
                Name = c.Name,
                IsActive = c.IsActive,
                ParentCategoryId = c.ParentCategoryId
            })
            .ToList();
    }

    public async Task CreateAsync(
        CategoryFormDto category,
        CancellationToken cancellationToken = default)
    {
        var name = NormalizeName(category.Name);

        ValidateName(name);

        var categories = await _categoryRepository.GetAllAsync(
            includeInactive: true,
            cancellationToken);

        await ValidateParentAsync(
            category.ParentCategoryId,
            categories,
            cancellationToken);

        if (await _categoryRepository.NameExistsAsync(
            name,
            cancellationToken: cancellationToken))
        {
            throw new InvalidOperationException(
                "Ya existe una categoría con ese nombre.");
        }

        var newCategory = new Category
        {
            Name = name,
            ParentCategoryId = category.ParentCategoryId,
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

        var name = NormalizeName(category.Name);

        ValidateName(name);

        var categories = await _categoryRepository.GetAllAsync(
            includeInactive: true,
            cancellationToken);

        await ValidateParentAsync(
            category.ParentCategoryId,
            categories,
            cancellationToken);

        ValidateNoCycle(
            id,
            category.ParentCategoryId,
            categories);

        if (await _categoryRepository.NameExistsAsync(
            name,
            excludedCategoryId: id,
            cancellationToken))
        {
            throw new InvalidOperationException(
                "Ya existe otra categoría con ese nombre.");
        }

        existingCategory.Name = name;
        existingCategory.ParentCategoryId = category.ParentCategoryId;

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
                "La categoría ya está inactiva.");
        }

        var categories = await _categoryRepository.GetAllAsync(
            includeInactive: true,
            cancellationToken);

        var categoriesById = categories.ToDictionary(c => c.Id);

        var hasActiveDescendants = categories.Any(c =>
            c.IsActive &&
            c.Id != id &&
            IsDescendantOf(c, id, categoriesById));

        if (hasActiveDescendants)
        {
            throw new InvalidOperationException(
                "No se puede desactivar esta categoría porque tiene subcategorías activas. " +
                "Primero desactivá sus subcategorías.");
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

    private static Task ValidateParentAsync(
        int? parentCategoryId,
        IReadOnlyList<Category> categories,
        CancellationToken cancellationToken)
    {
        if (!parentCategoryId.HasValue)
        {
            return Task.CompletedTask;
        }

        var parent = categories.FirstOrDefault(
            c => c.Id == parentCategoryId.Value);

        if (parent is null)
        {
            throw new InvalidOperationException(
                "La categoría padre seleccionada no existe.");
        }

        if (!parent.IsActive)
        {
            throw new InvalidOperationException(
                "No se puede utilizar una categoría padre que está inactiva.");
        }

        return Task.CompletedTask;
    }

    private static void ValidateNoCycle(
        int categoryId,
        int? proposedParentId,
        IReadOnlyList<Category> categories)
    {
        if (!proposedParentId.HasValue)
        {
            return;
        }

        var categoriesById = categories.ToDictionary(c => c.Id);
        var visited = new HashSet<int>();

        var currentId = proposedParentId.Value;

        while (visited.Add(currentId))
        {
            if (currentId == categoryId)
            {
                throw new InvalidOperationException(
                    "No se puede asignar esta categoría como padre porque generaría una jerarquía circular.");
            }

            if (!categoriesById.TryGetValue(currentId, out var current))
            {
                break;
            }

            if (!current.ParentCategoryId.HasValue)
            {
                break;
            }

            currentId = current.ParentCategoryId.Value;
        }
    }

    private static bool IsDescendantOf(
        Category category,
        int ancestorId,
        IReadOnlyDictionary<int, Category> categoriesById)
    {
        var visited = new HashSet<int>();
        var currentParentId = category.ParentCategoryId;

        while (currentParentId.HasValue &&
               visited.Add(currentParentId.Value))
        {
            if (currentParentId.Value == ancestorId)
            {
                return true;
            }

            if (!categoriesById.TryGetValue(
                currentParentId.Value,
                out var parent))
            {
                break;
            }

            currentParentId = parent.ParentCategoryId;
        }

        return false;
    }
}
