
using MafemaPOS.Application.Interfaces;
using MafemaPOS.Application.Sales;
using MafemaPOS.Domain.Entities;
using MafemaPOS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MafemaPOS.Infrastructure.Repositories;

public class SaleRepository : ISaleRepository
{
    private readonly IDbContextFactory<AppDbContext> _contextFactory;

    public SaleRepository(IDbContextFactory<AppDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<IReadOnlyList<Sale>> GetByDateRangeAsync(
    DateTime fromDate,
    DateTime toDate,
    CancellationToken cancellationToken = default)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync(cancellationToken);

        var startDate = fromDate.Date;
        var endDateExclusive = toDate.Date.AddDays(1);

        return await context.Sales
            .AsNoTracking()
            .Where(s =>
                s.CreatedAt >= startDate &&
                s.CreatedAt < endDateExclusive)
            .Include(s => s.Details)
            .Include(s => s.Payments)
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync(cancellationToken);
    }


    public async Task<SaleCreationResult> CreateAsync(
        Sale sale,
        CancellationToken cancellationToken = default)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync(cancellationToken);

        await using var transaction =
            await context.Database.BeginTransactionAsync(cancellationToken);

        // 1. Validar que la venta tenga detalles y pagos.
        if (sale.Details.Count == 0)
        {
            return SaleCreationResult.Failure(
                "La venta debe contener al menos un producto.");
        }

        if (sale.Payments.Count == 0)
        {
            return SaleCreationResult.Failure(
                "La venta debe tener al menos un medio de pago.");
        }

        // 2. Obtener los productos desde la base de datos.
        var productIds = sale.Details
            .Select(d => d.ProductId)
            .Distinct()
            .ToList();

        var products = await context.Products
            .Where(p => productIds.Contains(p.Id))
            .ToListAsync(cancellationToken);

        var productsById = products.ToDictionary(p => p.Id);

        // 3. Validar productos y completar los datos de cada detalle.
        decimal total = 0;

        foreach (var detail in sale.Details)
        {
            if (!productsById.TryGetValue(
                detail.ProductId, out var product))
            {
                return SaleCreationResult.Failure(
                    $"No se encontró el producto con ID {detail.ProductId}.");
            }

            if (!product.IsActive)
            {
                return SaleCreationResult.Failure(
                    $"El producto '{product.Name}' está inactivo.");
            }

            if (product.Stock < detail.Quantity)
            {
                return SaleCreationResult.Failure(
                    $"Stock insuficiente para '{product.Name}'. " +
                    $"Disponible: {product.Stock}.");
            }

            detail.ProductName = product.Name;
            detail.UnitPrice = product.SalePrice;

            detail.Subtotal = decimal.Round(
                detail.Quantity * detail.UnitPrice,
                2,
                MidpointRounding.AwayFromZero);

            total += detail.Subtotal;
        }

        sale.Total = total;

        // 4. Verificar que los pagos cubran exactamente la venta.
        decimal paymentsTotal = sale.Payments.Sum(p => p.Amount);

        if (paymentsTotal != sale.Total)
        {
            return SaleCreationResult.Failure(
                $"El total de los pagos ({paymentsTotal:C}) " +
                $"no coincide con el total de la venta ({sale.Total:C}).");
        }

        // 5. Consumir las capas de inventario utilizando FIFO.
        foreach (var detail in sale.Details)
        {
            var product = productsById[detail.ProductId];

            var layers = await context.InventoryLayers
                .Where(l =>
                    l.ProductId == product.Id &&
                    l.RemainingQuantity > 0)
                // El stock inicial se consume antes que las compras.
                .OrderBy(l => l.PurchaseDetailId == null ? 0 : 1)
                .ThenBy(l => l.CreatedAt)
                .ThenBy(l => l.Id)
                .ToListAsync(cancellationToken);

            decimal availableLayerStock = layers.Sum(
                l => l.RemainingQuantity);

            if (availableLayerStock < detail.Quantity)
            {
                return SaleCreationResult.Failure(
                    $"Las capas FIFO no contienen stock suficiente " +
                    $"para '{product.Name}'. " +
                    $"Disponible en capas: {availableLayerStock}.");
            }

            decimal remainingToConsume = detail.Quantity;
            decimal totalCost = 0;

            foreach (var layer in layers)
            {
                if (remainingToConsume <= 0)
                    break;

                decimal quantityToConsume = Math.Min(
                    remainingToConsume,
                    layer.RemainingQuantity);

                // Registrar el origen y costo de las unidades vendidas.
                var allocation = new SaleDetailAllocation
                {
                    SaleDetail = detail,
                    InventoryLayerId = layer.Id,
                    Quantity = quantityToConsume,
                    UnitCostPrice = layer.UnitCostPrice
                };

                detail.Allocations.Add(allocation);

                // Actualizar la cantidad restante de la capa.
                layer.RemainingQuantity -= quantityToConsume;

                totalCost += quantityToConsume * layer.UnitCostPrice;
                remainingToConsume -= quantityToConsume;
            }

            // Guardar el costo unitario promedio ponderado de esta línea.
            detail.UnitCostPrice = decimal.Round(
                totalCost / detail.Quantity,
                2,
                MidpointRounding.AwayFromZero);

            // Mantener actualizado el stock general del producto.
            product.Stock -= detail.Quantity;
        }

        // 6. Guardar la venta, asignaciones y cambios de inventario.
        context.Sales.Add(sale);

        await context.SaveChangesAsync(cancellationToken);

        // 7. Confirmar la transacción.
        await transaction.CommitAsync(cancellationToken);

        return SaleCreationResult.Success(sale.Id);
    }
}
