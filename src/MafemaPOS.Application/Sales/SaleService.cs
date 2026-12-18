using MafemaPOS.Application.Interfaces;
using MafemaPOS.Domain.Entities;

namespace MafemaPOS.Application.Sales;

public class SaleService : ISaleService
{
    private readonly ISaleRepository _saleRepository;

    public SaleService(ISaleRepository saleRepository)
    {
        _saleRepository = saleRepository;
    }

    public async Task<IReadOnlyList<SaleDto>> GetByDateRangeAsync(
    DateTime fromDate,
    DateTime toDate,
    CancellationToken cancellationToken = default)
    {
        if (fromDate.Date > toDate.Date)
        {
            throw new ArgumentException(
                "La fecha inicial no puede ser posterior a la fecha final.");
        }

        var sales = await _saleRepository.GetByDateRangeAsync(
            fromDate,
            toDate,
            cancellationToken);

        return sales.Select(s => new SaleDto
        {
            Id = s.Id,
            CreatedAt = s.CreatedAt,
            Total = s.Total,
            Status = s.Status,

            Details = s.Details.Select(d => new SaleDetailDto
            {
                ProductId = d.ProductId,
                ProductName = d.ProductName,
                Quantity = d.Quantity,
                UnitPrice = d.UnitPrice,
                UnitCostPrice = d.UnitCostPrice,
                Subtotal = d.Subtotal
            }).ToList(),

            Payments = s.Payments.Select(p => new SalePaymentDto
            {
                Method = p.Method,
                Amount = p.Amount
            }).ToList()
        }).ToList();
    }

    public async Task<SaleCreationResult> RegisterAsync(
        SaleFormDto form,
        CancellationToken cancellationToken = default)
    {
        if (form.Details == null || form.Details.Count == 0)
        {
            return SaleCreationResult.Failure(
                "La venta debe contener al menos un producto.");
        }

        if (form.Payments == null || form.Payments.Count == 0)
        {
            return SaleCreationResult.Failure(
                "La venta debe tener al menos un medio de pago.");
        }

        // Validar cantidades y productos repetidos.
        foreach (var detail in form.Details)
        {
            if (detail.ProductId <= 0)
            {
                return SaleCreationResult.Failure(
                    "Se encontró un producto inválido.");
            }

            if (detail.Quantity <= 0)
            {
                return SaleCreationResult.Failure(
                    "Las cantidades deben ser mayores a cero.");
            }

            if (detail.Quantity != decimal.Round(detail.Quantity, 3))
            {
                return SaleCreationResult.Failure(
                    "Las cantidades admiten hasta tres decimales.");
            }
        }

        if (form.Details
            .GroupBy(d => d.ProductId)
            .Any(group => group.Count() > 1))
        {
            return SaleCreationResult.Failure(
                "No se puede agregar el mismo producto más de una vez. " +
                "Modificá la cantidad de la línea existente.");
        }

        // Validar pagos.
        foreach (var payment in form.Payments)
        {
            if (!Enum.IsDefined(typeof(
                MafemaPOS.Domain.Enums.PaymentMethod), payment.Method))
            {
                return SaleCreationResult.Failure(
                    "Se seleccionó un medio de pago inválido.");
            }

            if (payment.Amount <= 0)
            {
                return SaleCreationResult.Failure(
                    "Los importes de los pagos deben ser mayores a cero.");
            }

            if (payment.Amount != decimal.Round(payment.Amount, 2))
            {
                return SaleCreationResult.Failure(
                    "Los importes de los pagos admiten hasta dos decimales.");
            }
        }

        // Construir la venta con los datos recibidos.
        // Los precios y los nombres se completarán desde la base de datos.
        var sale = new Sale
        {
            CreatedAt = DateTime.Now,
            Details = form.Details.Select(d => new SaleDetail
            {
                ProductId = d.ProductId,
                Quantity = d.Quantity
            }).ToList(),

            Payments = form.Payments.Select(p => new SalePayment
            {
                Method = p.Method,
                Amount = p.Amount
            }).ToList()
        };

        return await _saleRepository.CreateAsync(
            sale,
            cancellationToken);
    }
}