
namespace MafemaPOS.Application.CashRegister;

public interface ICashRegisterService
{
    Task<CashRegisterCurrentDto?> GetCurrentAsync(
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CashRegisterHistoryDto>> GetHistoryAsync(
        CancellationToken cancellationToken = default);

    Task OpenAsync(
        CashRegisterOpenFormDto input,
        CancellationToken cancellationToken = default);

    Task CloseAsync(
        CashRegisterCloseFormDto input,
        CancellationToken cancellationToken = default);
}
