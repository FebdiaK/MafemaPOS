
using MafemaPOS.Application.Interfaces;
using MafemaPOS.Domain.Entities;
using MafemaPOS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MafemaPOS.Infrastructure.Repositories;

public class PurchaseRepository : IPurchaseRepository
{
    private readonly IDbContextFactory<AppDbContext> _contextFactory;

    public PurchaseRepository(
        IDbContextFactory<AppDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<IReadOnlyList<Purchase>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync(cancellationToken);

        return await context.Purchases
            .AsNoTracking()
            .Include(p => p.Supplier)
            .Include(p => p.Details)
            .OrderByDescending(p => p.ReceivedAt)
            .ThenByDescending(p => p.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<Supplier?> GetSupplierByIdAsync(
        int supplierId,
        CancellationToken cancellationToken = default)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync(cancellationToken);

        return await context.Suppliers
            .AsNoTracking()
            .FirstOrDefaultAsync(
                s => s.Id == supplierId,
                cancellationToken);
    }

    public async Task<IReadOnlyList<Product>> GetProductsByIdsAsync(
        IReadOnlyCollection<int> productIds,
        CancellationToken cancellationToken = default)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync(cancellationToken);

        return await context.Products
            .AsNoTracking()
            .Where(p => productIds.Contains(p.Id))
            .ToListAsync(cancellationToken);
    }


    public async Task AddAsync(
        Purchase purchase,
        CancellationToken cancellationToken = default)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync(cancellationToken);

        await using var transaction =
            await context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            // 1. Guardar la compra y obtener los IDs de sus detalles.
            await context.Purchases.AddAsync(
                purchase,
                cancellationToken);

            await context.SaveChangesAsync(cancellationToken);

            // 2. Obtener los productos asociados.
            var productIds = purchase.Details
                .Select(d => d.ProductId)
                .Distinct()
                .ToList();

            var products = await context.Products
                .Where(p => productIds.Contains(p.Id))
                .ToDictionaryAsync(p => p.Id, cancellationToken);

            // 3. Actualizar stock, costo de referencia y crear capas FIFO.
            foreach (var detail in purchase.Details)
            {
                if (!products.TryGetValue(detail.ProductId, out var product))
                {
                    throw new InvalidOperationException(
                        $"No se encontró el producto '{detail.ProductName}'.");
                }

                if (!product.IsActive)
                {
                    throw new InvalidOperationException(
                        $"El producto '{product.Name}' está inactivo.");
                }

                // Incrementar el stock disponible.
                product.Stock += detail.Quantity;

                // Actualizar el costo de referencia con el último costo recibido.
                product.CostPrice = detail.UnitCostPrice;

                // Crear la capa FIFO correspondiente al ingreso.
                var inventoryLayer = new InventoryLayer
                {
                    ProductId = product.Id,
                    PurchaseDetailId = detail.Id,
                    CreatedAt = purchase.ReceivedAt,
                    InitialQuantity = detail.Quantity,
                    RemainingQuantity = detail.Quantity,
                    UnitCostPrice = detail.UnitCostPrice
                };

                await context.InventoryLayers.AddAsync(
                    inventoryLayer,
                    cancellationToken);
            }

            // 4. Guardar las modificaciones del inventario.
            await context.SaveChangesAsync(cancellationToken);

            // 5. Confirmar toda la operación.
            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

}
