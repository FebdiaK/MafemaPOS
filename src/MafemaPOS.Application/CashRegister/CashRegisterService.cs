
using MafemaPOS.Application.Interfaces;
using MafemaPOS.Domain.Entities;

namespace MafemaPOS.Application.CashRegister;

public class CashRegisterService : ICashRegisterService
{
    private readonly ICashRegisterRepository _repository;

    public CashRegisterService(
        ICashRegisterRepository repository)
    {
        _repository = repository;
    }

    public async Task<CashRegisterCurrentDto?> GetCurrentAsync(
        CancellationToken cancellationToken = default)
    {
        var session = await _repository.GetOpenSessionAsync(
            cancellationToken);

        if (session is null)
            return null;

        var cashFlow = await _repository.GetCashFlowAsync(
            session.OpenedAt.Date,
            DateTime.Today.AddDays(1),
            cancellationToken);

        return new CashRegisterCurrentDto
        {
            Id = session.Id,
            OpenedAt = session.OpenedAt,
            OpeningCash = session.OpeningCash,
            CashSales = cashFlow.CashSales,
            OtherIncome = cashFlow.OtherIncome,
            Expenses = cashFlow.Expenses,
            SupplierPayments = cashFlow.SupplierPayments,
            Withdrawals = cashFlow.Withdrawals
        };
    }

    public async Task<IReadOnlyList<CashRegisterHistoryDto>>
        GetHistoryAsync(
            CancellationToken cancellationToken = default)
    {
        var sessions = await _repository.GetClosedSessionsAsync(
            cancellationToken);

        return sessions.Select(s => new CashRegisterHistoryDto
        {
            Id = s.Id,
            OpenedAt = s.OpenedAt,
            OpeningCash = s.OpeningCash,
            ClosedAt = s.ClosedAt!.Value,
            ExpectedCash = s.ExpectedCashAtClose ?? 0m,
            CountedCash = s.CountedCashAtClose ?? 0m,
            Difference = s.Difference ?? 0m,
            OpeningNotes = s.OpeningNotes,
            ClosingNotes = s.ClosingNotes
        }).ToList();
    }

    public async Task OpenAsync(
        CashRegisterOpenFormDto input,
        CancellationToken cancellationToken = default)
    {
        if (input.OpeningCash < 0)
        {
            throw new InvalidOperationException(
                "El efectivo inicial no puede ser negativo.");
        }

        if (decimal.Round(input.OpeningCash, 2) != input.OpeningCash)
        {
            throw new InvalidOperationException(
                "El efectivo inicial admite como máximo dos decimales.");
        }

        string? notes = NormalizeOptionalValue(input.OpeningNotes);

        if (notes?.Length > 250)
        {
            throw new InvalidOperationException(
                "Las observaciones no pueden superar los 250 caracteres.");
        }

        var currentSession = await _repository.GetOpenSessionAsync(
            cancellationToken);

        if (currentSession is not null)
        {
            throw new InvalidOperationException(
                "Ya existe una caja abierta. Debés cerrarla antes de abrir otra.");
        }

        var session = new CashRegisterSession
        {
            OpenedAt = DateTime.Now,
            OpeningCash = input.OpeningCash,
            OpeningNotes = notes
        };

        await _repository.OpenAsync(session, cancellationToken);
    }

    public async Task CloseAsync(
        CashRegisterCloseFormDto input,
        CancellationToken cancellationToken = default)
    {
        if (input.CountedCash < 0)
        {
            throw new InvalidOperationException(
                "El efectivo contado no puede ser negativo.");
        }

        if (decimal.Round(input.CountedCash, 2) != input.CountedCash)
        {
            throw new InvalidOperationException(
                "El efectivo contado admite como máximo dos decimales.");
        }

        string? notes = NormalizeOptionalValue(input.ClosingNotes);

        if (notes?.Length > 250)
        {
            throw new InvalidOperationException(
                "Las observaciones no pueden superar los 250 caracteres.");
        }

        var session = await _repository.GetOpenSessionAsync(
            cancellationToken);

        if (session is null)
        {
            throw new InvalidOperationException(
                "No hay ninguna caja abierta para cerrar.");
        }

        await _repository.CloseAsync(
            session.Id,
            DateTime.Now,
            input.CountedCash,
            notes,
            cancellationToken);
    }

    private static string? NormalizeOptionalValue(string? value)
    {
        string? normalizedValue = value?.Trim();

        return string.IsNullOrWhiteSpace(normalizedValue)
            ? null
            : normalizedValue;
    }
}
