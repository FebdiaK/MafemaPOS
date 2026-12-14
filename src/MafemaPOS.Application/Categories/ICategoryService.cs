namespace MafemaPOS.Application.Categories;

public interface ICategoryService
{
    Task<IReadOnlyList<CategoryDto>> GetAllAsync(
        bool includeInactive = false,
        CancellationToken cancellationToken = default);

    Task CreateAsync(
        CategoryFormDto category,
        CancellationToken cancellationToken = default);

    Task UpdateAsync(
        int id,
        CategoryFormDto category,
        CancellationToken cancellationToken = default);

    Task DeactivateAsync(
        int id,
        CancellationToken cancellationToken = default);
}