
using MafemaPOS.Application.Interfaces;
using MafemaPOS.Domain.Entities;
using MafemaPOS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MafemaPOS.Infrastructure.Repositories;

public class PurchasePaymentRepository : IPurchasePaymentRepository
{
    private readonly IDbContextFactory<AppDbContext> _contextFactory;

    public PurchasePaymentRepository(
        IDbContextFactory<AppDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<IReadOnlyList<Purchase>> GetAllWithPaymentsAsync(
        CancellationToken cancellationToken = default)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync(cancellationToken);

        return await context.Purchases
            .AsNoTracking()
            .Include(p => p.Supplier)
            .Include(p => p.Payments)
            .OrderByDescending(p => p.ReceivedAt)
            .ThenByDescending(p => p.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        PurchasePayment payment,
        CancellationToken cancellationToken = default)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync(cancellationToken);

        await using var transaction =
            await context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var purchase = await context.Purchases
                .Include(p => p.Payments)
                .FirstOrDefaultAsync(
                    p => p.Id == payment.PurchaseId,
                    cancellationToken);

            if (purchase is null)
            {
                throw new InvalidOperationException(
                    "La compra seleccionada no existe.");
            }

            decimal totalPaid = purchase.Payments.Sum(p => p.Amount);

            decimal balance = purchase.Total - totalPaid;

            if (payment.Amount > balance)
            {
                throw new InvalidOperationException(
                    $"El importe supera el saldo pendiente de {balance:C2}.");
            }

            await context.PurchasePayments.AddAsync(
                payment,
                cancellationToken);

            await context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }
}
