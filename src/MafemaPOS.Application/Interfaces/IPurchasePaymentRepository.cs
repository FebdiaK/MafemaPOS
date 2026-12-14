
using MafemaPOS.Domain.Entities;

namespace MafemaPOS.Application.Interfaces;

public interface IPurchasePaymentRepository
{
    Task<IReadOnlyList<Purchase>> GetAllWithPaymentsAsync(
        CancellationToken cancellationToken = default);

    Task AddAsync(
        PurchasePayment payment,
        CancellationToken cancellationToken = default);
}
