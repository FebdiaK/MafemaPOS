
using MafemaPOS.Application.CashRegister;
using MafemaPOS.Domain.Entities;

namespace MafemaPOS.Application.Interfaces;

public interface ICashRegisterRepository
{
    Task<CashRegisterSession?> GetOpenSessionAsync(
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CashRegisterSession>> GetClosedSessionsAsync(
        CancellationToken cancellationToken = default);

    Task<CashRegisterCashFlowDto> GetCashFlowAsync(
        DateTime from,
        DateTime toExclusive,
        CancellationToken cancellationToken = default);

    Task OpenAsync(
        CashRegisterSession session,
        CancellationToken cancellationToken = default);

    Task CloseAsync(
        int sessionId,
        DateTime closedAt,
        decimal countedCash,
        string? closingNotes,
        CancellationToken cancellationToken = default);
}
