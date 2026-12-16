namespace MafemaPOS.Application.Products;

public interface IProductService
{
    Task<IReadOnlyList<ProductDto>> GetAllAsync(
        string? searchTerm = null,
        bool includeInactive = false,
        CancellationToken cancellationToken = default,
        ProductSearchMode searchMode = ProductSearchMode.All,
        bool includeOutOfStock = true);

    Task CreateAsync(
        ProductFormDto product,
        CancellationToken cancellationToken = default);

    Task UpdateAsync(
        int id,
        ProductFormDto product,
        CancellationToken cancellationToken = default);

    Task DeactivateAsync(
        int id,
        CancellationToken cancellationToken = default);
}