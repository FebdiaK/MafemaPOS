using MafemaPOS.Application.Products;
using MafemaPOS.Domain.Entities;

namespace MafemaPOS.Application.Interfaces;

public interface IProductRepository
{
    Task<IReadOnlyList<Product>> GetAllAsync(
        string? searchTerm,
        bool includeInactive,
        CancellationToken cancellationToken = default,
        ProductSearchMode searchMode = ProductSearchMode.All,
        bool includeOutOfStock = true);

    Task<Product?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<bool> BarcodeExistsAsync(
        string barcode,
        int? excludedProductId = null,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        Product product,
        CancellationToken cancellationToken = default);

    Task UpdateAsync(
        Product product,
        CancellationToken cancellationToken = default);
}