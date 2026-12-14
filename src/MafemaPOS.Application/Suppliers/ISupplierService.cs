namespace MafemaPOS.Application.Suppliers;

public interface ISupplierService
{
    Task<IReadOnlyList<SupplierDto>> GetAllAsync(
        bool includeInactive = false,
        CancellationToken cancellationToken = default);

    Task CreateAsync(
        SupplierFormDto supplier,
        CancellationToken cancellationToken = default);

    Task UpdateAsync(
        int id,
        SupplierFormDto supplier,
        CancellationToken cancellationToken = default);

    Task DeactivateAsync(
        int id,
        CancellationToken cancellationToken = default);
}