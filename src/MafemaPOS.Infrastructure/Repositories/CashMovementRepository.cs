
using MafemaPOS.Application.Interfaces;
using MafemaPOS.Domain.Entities;
using MafemaPOS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MafemaPOS.Infrastructure.Repositories;

public class CashMovementRepository : ICashMovementRepository
{
    private readonly IDbContextFactory<AppDbContext> _contextFactory;

    public CashMovementRepository(
        IDbContextFactory<AppDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<IReadOnlyList<CashMovement>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync(cancellationToken);

        return await context.CashMovements
            .AsNoTracking()
            .OrderByDescending(m => m.OccurredAt)
            .ThenByDescending(m => m.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        CashMovement movement,
        CancellationToken cancellationToken = default)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync(cancellationToken);

        await context.CashMovements.AddAsync(
            movement,
            cancellationToken);

        await context.SaveChangesAsync(cancellationToken);
    }
}
