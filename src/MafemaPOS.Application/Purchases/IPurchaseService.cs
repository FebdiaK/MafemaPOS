
namespace MafemaPOS.Application.Purchases;

public interface IPurchaseService
{
    Task<IReadOnlyList<PurchaseDto>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task CreateAsync(
        PurchaseFormDto purchase,
        CancellationToken cancellationToken = default);
}
