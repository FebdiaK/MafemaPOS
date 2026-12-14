
namespace MafemaPOS.Application.CashMovements;

public interface ICashMovementService
{
    Task<IReadOnlyList<CashMovementDto>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task CreateAsync(
        CashMovementFormDto input,
        CancellationToken cancellationToken = default);
}
