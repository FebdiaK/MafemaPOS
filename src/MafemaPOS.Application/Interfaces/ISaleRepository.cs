using MafemaPOS.Application.Sales;
using MafemaPOS.Domain.Entities;

namespace MafemaPOS.Application.Interfaces;

public interface ISaleRepository
{
    Task<IReadOnlyList<Sale>> GetByDateRangeAsync(
        DateTime fromDate,
        DateTime toDate,
        CancellationToken cancellationToken = default);

    Task<SaleCreationResult> CreateAsync(
        Sale sale,
        CancellationToken cancellationToken = default);
}