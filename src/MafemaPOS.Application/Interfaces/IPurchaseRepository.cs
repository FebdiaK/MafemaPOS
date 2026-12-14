
using MafemaPOS.Domain.Entities;

namespace MafemaPOS.Application.Interfaces;

public interface IPurchaseRepository
{
    Task<IReadOnlyList<Purchase>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<Supplier?> GetSupplierByIdAsync(
        int supplierId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Product>> GetProductsByIdsAsync(
        IReadOnlyCollection<int> productIds,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        Purchase purchase,
        CancellationToken cancellationToken = default);
}
