
using MafemaPOS.Application.CashRegister;
using MafemaPOS.Application.Interfaces;
using MafemaPOS.Domain.Entities;
using MafemaPOS.Domain.Enums;
using MafemaPOS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MafemaPOS.Infrastructure.Repositories;

public class CashRegisterRepository : ICashRegisterRepository
{
    private readonly IDbContextFactory<AppDbContext> _contextFactory;

    public CashRegisterRepository(
        IDbContextFactory<AppDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<CashRegisterSession?> GetOpenSessionAsync(
        CancellationToken cancellationToken = default)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync(cancellationToken);

        return await context.CashRegisterSessions
            .AsNoTracking()
            .FirstOrDefaultAsync(
                s => s.ClosedAt == null,
                cancellationToken);
    }

    public async Task<IReadOnlyList<CashRegisterSession>>
        GetClosedSessionsAsync(
            CancellationToken cancellationToken = default)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync(cancellationToken);

        return await context.CashRegisterSessions
            .AsNoTracking()
            .Where(s => s.ClosedAt != null)
            .OrderByDescending(s => s.ClosedAt)
            .ThenByDescending(s => s.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<CashRegisterCashFlowDto> GetCashFlowAsync(
        DateTime from,
        DateTime toExclusive,
        CancellationToken cancellationToken = default)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync(cancellationToken);

        return await CalculateCashFlowAsync(
            context,
            from,
            toExclusive,
            cancellationToken);
    }

    public async Task OpenAsync(
        CashRegisterSession session,
        CancellationToken cancellationToken = default)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync(cancellationToken);

        await using var transaction =
            await context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            bool alreadyOpen = await context.CashRegisterSessions
                .AnyAsync(
                    s => s.ClosedAt == null,
                    cancellationToken);

            if (alreadyOpen)
            {
                throw new InvalidOperationException(
                    "Ya existe una caja abierta.");
            }

            await context.CashRegisterSessions.AddAsync(
                session,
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

    public async Task CloseAsync(
        int sessionId,
        DateTime closedAt,
        decimal countedCash,
        string? closingNotes,
        CancellationToken cancellationToken = default)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync(cancellationToken);

        await using var transaction =
            await context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var session = await context.CashRegisterSessions
                .FirstOrDefaultAsync(
                    s => s.Id == sessionId && s.ClosedAt == null,
                    cancellationToken);

            if (session is null)
            {
                throw new InvalidOperationException(
                    "La caja seleccionada no existe o ya está cerrada.");
            }

            var cashFlow = await CalculateCashFlowAsync(
                context,
                session.OpenedAt.Date,
                closedAt.Date.AddDays(1),
                cancellationToken);

            decimal expectedCash = session.OpeningCash +
                                   cashFlow.NetMovement;

            session.ClosedAt = closedAt;
            session.ExpectedCashAtClose = expectedCash;
            session.CountedCashAtClose = countedCash;
            session.Difference = countedCash - expectedCash;
            session.ClosingNotes = closingNotes;

            await context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }


    private static async Task<CashRegisterCashFlowDto>
        CalculateCashFlowAsync(
            AppDbContext context,
            DateTime from,
            DateTime toExclusive,
            CancellationToken cancellationToken)
    {
        var cashSaleAmounts = await context.SalePayments
            .Where(p =>
                p.Method == PaymentMethod.Cash &&
                p.Sale != null &&
                p.Sale.Status == SaleStatus.Completed &&
                p.Sale.CreatedAt >= from &&
                p.Sale.CreatedAt < toExclusive)
            .Select(p => p.Amount)
            .ToListAsync(cancellationToken);

        var otherIncomeAmounts = await context.CashMovements
            .Where(m =>
                m.PaymentMethod == PaymentMethod.Cash &&
                m.Type == CashMovementType.OtherIncome &&
                m.OccurredAt >= from &&
                m.OccurredAt < toExclusive)
            .Select(m => m.Amount)
            .ToListAsync(cancellationToken);

        var expenseAmounts = await context.CashMovements
            .Where(m =>
                m.PaymentMethod == PaymentMethod.Cash &&
                m.Type == CashMovementType.Expense &&
                m.OccurredAt >= from &&
                m.OccurredAt < toExclusive)
            .Select(m => m.Amount)
            .ToListAsync(cancellationToken);

        var withdrawalAmounts = await context.CashMovements
            .Where(m =>
                m.PaymentMethod == PaymentMethod.Cash &&
                m.Type == CashMovementType.Withdrawal &&
                m.OccurredAt >= from &&
                m.OccurredAt < toExclusive)
            .Select(m => m.Amount)
            .ToListAsync(cancellationToken);

        var supplierPaymentAmounts = await context.PurchasePayments
            .Where(p =>
                p.PaymentMethod == PaymentMethod.Cash &&
                p.PaidAt >= from &&
                p.PaidAt < toExclusive)
            .Select(p => p.Amount)
            .ToListAsync(cancellationToken);

        return new CashRegisterCashFlowDto
        {
            CashSales = cashSaleAmounts.Sum(),
            OtherIncome = otherIncomeAmounts.Sum(),
            Expenses = expenseAmounts.Sum(),
            Withdrawals = withdrawalAmounts.Sum(),
            SupplierPayments = supplierPaymentAmounts.Sum()
        };
    }

}
