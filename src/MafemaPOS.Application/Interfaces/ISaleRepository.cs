using MafemaPOS.Application.Sales;
using MafemaPOS.Domain.Entities;

namespace MafemaPOS.Application.Interfaces;

public interface ISaleRepository
{
    Task<IReadOnlyList<Sale>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<SaleCreationResult> CreateAsync(
        Sale sale,
        CancellationToken cancellationToken = default);
}