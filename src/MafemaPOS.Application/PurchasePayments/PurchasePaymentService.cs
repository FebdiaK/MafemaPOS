
using MafemaPOS.Application.Interfaces;
using MafemaPOS.Domain.Entities;
using MafemaPOS.Domain.Enums;

namespace MafemaPOS.Application.PurchasePayments;

public class PurchasePaymentService : IPurchasePaymentService
{
    private readonly IPurchasePaymentRepository _repository;

    public PurchasePaymentService(
        IPurchasePaymentRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<PurchasePaymentPurchaseDto>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var purchases = await _repository.GetAllWithPaymentsAsync(
            cancellationToken);

        return purchases.Select(p =>
        {
            var payments = p.Payments
                .OrderByDescending(payment => payment.PaidAt)
                .ThenByDescending(payment => payment.Id)
                .Select(payment => new PurchasePaymentDto
                {
                    Id = payment.Id,
                    PaidAt = payment.PaidAt,
                    Amount = payment.Amount,
                    PaymentMethod = GetPaymentMethodName(
                        payment.PaymentMethod),
                    Notes = payment.Notes
                })
                .ToList();

            decimal paid = payments.Sum(payment => payment.Amount);

            return new PurchasePaymentPurchaseDto
            {
                PurchaseId = p.Id,
                SupplierName = p.Supplier?.Name ?? "Proveedor desconocido",
                ReceivedAt = p.ReceivedAt,
                Total = p.Total,
                Paid = paid,
                Balance = p.Total - paid,
                Payments = payments
            };
        }).ToList();
    }

    public async Task CreateAsync(
        PurchasePaymentFormDto input,
        CancellationToken cancellationToken = default)
    {
        if (input.PurchaseId <= 0)
        {
            throw new InvalidOperationException(
                "Debés seleccionar una compra.");
        }

        if (input.PaidAt == default)
        {
            throw new InvalidOperationException(
                "La fecha del pago es obligatoria.");
        }

        if (input.Amount <= 0)
        {
            throw new InvalidOperationException(
                "El importe debe ser mayor que cero.");
        }

        if (decimal.Round(input.Amount, 2) != input.Amount)
        {
            throw new InvalidOperationException(
                "El importe admite como máximo dos decimales.");
        }

        if (input.PaymentMethod != PaymentMethod.Cash &&
            input.PaymentMethod != PaymentMethod.Transfer)
        {
            throw new InvalidOperationException(
                "Seleccioná efectivo o transferencia como medio de pago.");
        }

        string? notes = NormalizeOptionalValue(input.Notes);

        if (notes?.Length > 250)
        {
            throw new InvalidOperationException(
                "Las observaciones no pueden superar los 250 caracteres.");
        }

        var payment = new PurchasePayment
        {
            PurchaseId = input.PurchaseId,
            PaidAt = input.PaidAt,
            Amount = input.Amount,
            PaymentMethod = input.PaymentMethod,
            Notes = notes
        };

        await _repository.AddAsync(payment, cancellationToken);
    }

    private static string GetPaymentMethodName(PaymentMethod method)
    {
        return method switch
        {
            PaymentMethod.Cash => "Efectivo",
            PaymentMethod.Transfer => "Transferencia",
            _ => "Otro"
        };
    }

    private static string? NormalizeOptionalValue(string? value)
    {
        string? normalizedValue = value?.Trim();

        return string.IsNullOrWhiteSpace(normalizedValue)
            ? null
            : normalizedValue;
    }
}
