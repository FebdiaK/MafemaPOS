
namespace MafemaPOS.Application.PurchasePayments;

public interface IPurchasePaymentService
{
    Task<IReadOnlyList<PurchasePaymentPurchaseDto>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task CreateAsync(
        PurchasePaymentFormDto input,
        CancellationToken cancellationToken = default);
}
