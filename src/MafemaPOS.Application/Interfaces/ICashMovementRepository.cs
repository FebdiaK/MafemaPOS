
using MafemaPOS.Domain.Entities;

namespace MafemaPOS.Application.Interfaces;

public interface ICashMovementRepository
{
    Task<IReadOnlyList<CashMovement>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task AddAsync(
        CashMovement movement,
        CancellationToken cancellationToken = default);
}
