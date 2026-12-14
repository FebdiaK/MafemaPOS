
using MafemaPOS.Application.Interfaces;
using MafemaPOS.Domain.Entities;

namespace MafemaPOS.Application.Purchases;

public class PurchaseService : IPurchaseService
{
    private readonly IPurchaseRepository _purchaseRepository;

    public PurchaseService(IPurchaseRepository purchaseRepository)
    {
        _purchaseRepository = purchaseRepository;
    }

    public async Task<IReadOnlyList<PurchaseDto>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var purchases = await _purchaseRepository.GetAllAsync(
            cancellationToken);

        return purchases.Select(p => new PurchaseDto
        {
            Id = p.Id,
            SupplierId = p.SupplierId,
            SupplierName = p.Supplier?.Name ?? "Proveedor desconocido",
            ReceivedAt = p.ReceivedAt,
            Total = p.Total,
            Notes = p.Notes,
            Details = p.Details.Select(d => new PurchaseDetailDto
            {
                ProductId = d.ProductId,
                ProductName = d.ProductName,
                Quantity = d.Quantity,
                UnitCostPrice = d.UnitCostPrice,
                Subtotal = d.Subtotal
            }).ToList()
        }).ToList();
    }

    public async Task CreateAsync(
        PurchaseFormDto input,
        CancellationToken cancellationToken = default)
    {
        if (input.SupplierId <= 0)
        {
            throw new InvalidOperationException(
                "Debés seleccionar un proveedor.");
        }

        if (input.ReceivedAt == default)
        {
            throw new InvalidOperationException(
                "La fecha de recepción es obligatoria.");
        }

        if (input.Details is null || input.Details.Count == 0)
        {
            throw new InvalidOperationException(
                "La compra debe contener al menos un producto.");
        }

        string? normalizedNotes = NormalizeOptionalValue(input.Notes);

        if (normalizedNotes?.Length > 500)
        {
            throw new InvalidOperationException(
                "Las observaciones no pueden superar los 500 caracteres.");
        }

        var supplier = await _purchaseRepository.GetSupplierByIdAsync(
            input.SupplierId,
            cancellationToken);

        if (supplier is null)
        {
            throw new InvalidOperationException(
                "El proveedor seleccionado no existe.");
        }

        if (!supplier.IsActive)
        {
            throw new InvalidOperationException(
                "No se pueden registrar compras a proveedores inactivos.");
        }

        var productIds = input.Details
            .Select(d => d.ProductId)
            .ToList();

        if (productIds.Any(id => id <= 0))
        {
            throw new InvalidOperationException(
                "Hay productos inválidos en el detalle de la compra.");
        }

        if (productIds.Distinct().Count() != productIds.Count)
        {
            throw new InvalidOperationException(
                "No podés agregar el mismo producto más de una vez. Modificá su cantidad en el detalle existente.");
        }

        foreach (var detail in input.Details)
        {
            if (detail.Quantity <= 0)
            {
                throw new InvalidOperationException(
                    "Todas las cantidades deben ser mayores que cero.");
            }

            if (decimal.Round(detail.Quantity, 3) != detail.Quantity)
            {
                throw new InvalidOperationException(
                    "Las cantidades admiten como máximo tres decimales.");
            }

            if (detail.UnitCostPrice <= 0)
            {
                throw new InvalidOperationException(
                    "Todos los costos unitarios deben ser mayores que cero.");
            }

            if (decimal.Round(detail.UnitCostPrice, 2) != detail.UnitCostPrice)
            {
                throw new InvalidOperationException(
                    "Los costos unitarios admiten como máximo dos decimales.");
            }
        }

        var products = await _purchaseRepository.GetProductsByIdsAsync(
            productIds,
            cancellationToken);

        if (products.Count != productIds.Count)
        {
            throw new InvalidOperationException(
                "Uno o más productos seleccionados no existen.");
        }

        var productsById = products.ToDictionary(p => p.Id);

        var details = new List<PurchaseDetail>();

        foreach (var inputDetail in input.Details)
        {
            var product = productsById[inputDetail.ProductId];

            if (!product.IsActive)
            {
                throw new InvalidOperationException(
                    $"El producto '{product.Name}' está inactivo.");
            }

            decimal subtotal = decimal.Round(
                inputDetail.Quantity * inputDetail.UnitCostPrice,
                2,
                MidpointRounding.AwayFromZero);

            details.Add(new PurchaseDetail
            {
                ProductId = product.Id,
                ProductName = product.Name,
                Quantity = inputDetail.Quantity,
                UnitCostPrice = inputDetail.UnitCostPrice,
                Subtotal = subtotal
            });
        }

        decimal total = details.Sum(d => d.Subtotal);

        if (total <= 0)
        {
            throw new InvalidOperationException(
                "El total de la compra debe ser mayor que cero.");
        }

        var purchase = new Purchase
        {
            SupplierId = supplier.Id,
            ReceivedAt = input.ReceivedAt,
            Notes = normalizedNotes,
            Total = total,
            Details = details
        };

        await _purchaseRepository.AddAsync(
            purchase,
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
