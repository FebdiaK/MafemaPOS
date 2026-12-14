using MafemaPOS.Application.Reports.DTOs;
using MafemaPOS.Application.Reports.Interfaces;
using MafemaPOS.Domain.Enums;
using MafemaPOS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MafemaPOS.Infrastructure.Repositories;

public class ReportRepository : IReportRepository
{
    private readonly IDbContextFactory<AppDbContext> _contextFactory;

    public ReportRepository(
        IDbContextFactory<AppDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<FinancialSummaryDto> GetFinancialSummaryAsync(
        DateTime fromDate,
        DateTime to,
        CancellationToken cancellationToken = default)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync(cancellationToken);

        // Se utiliza un intervalo [fromDate, toExclusive) para incluir todo el día final, independientemente de su hora.
        var toExclusive = to.Date.AddDays(1);

        var salesQuery = context.Sales
            .AsNoTracking()
            .Where(s =>
                s.Status == SaleStatus.Completed &&
                s.CreatedAt >= fromDate &&
                s.CreatedAt < toExclusive);

        var totalSales = await salesQuery
            .SumAsync(s => (decimal?)s.Total, cancellationToken) ?? 0m;

        var salesCount = await salesQuery
            .CountAsync(cancellationToken);

        var saleIdsQuery = salesQuery.Select(s => s.Id);

        var paymentsQuery = context.SalePayments
            .AsNoTracking()
            .Where(p => saleIdsQuery.Contains(p.SaleId));

        var cashSales = await paymentsQuery
            .Where(p => p.Method == PaymentMethod.Cash)
            .SumAsync(p => (decimal?)p.Amount, cancellationToken) ?? 0m;

        var transferSales = await paymentsQuery
            .Where(p => p.Method == PaymentMethod.Transfer)
            .SumAsync(p => (decimal?)p.Amount, cancellationToken) ?? 0m;

        var otherSales = await paymentsQuery
            .Where(p => p.Method == PaymentMethod.Other)
            .SumAsync(p => (decimal?)p.Amount, cancellationToken) ?? 0m;

        var costOfGoodsSold = await context.SaleDetailAllocations
            .AsNoTracking()
            .Where(a => saleIdsQuery.Contains(a.SaleDetail!.SaleId))
            .SumAsync(
                a => (decimal?)(a.Quantity * a.UnitCostPrice),
                cancellationToken) ?? 0m;

        var movementsQuery = context.CashMovements
            .AsNoTracking()
            .Where(m =>
                m.OccurredAt >= fromDate &&
                m.OccurredAt < toExclusive);

        var operatingExpenses = await movementsQuery
            .Where(m => m.Type == CashMovementType.Expense)
            .SumAsync(m => (decimal?)m.Amount, cancellationToken) ?? 0m;

        var otherIncome = await movementsQuery
            .Where(m => m.Type == CashMovementType.OtherIncome)
            .SumAsync(m => (decimal?)m.Amount, cancellationToken) ?? 0m;

        var withdrawals = await movementsQuery
            .Where(m => m.Type == CashMovementType.Withdrawal)
            .SumAsync(m => (decimal?)m.Amount, cancellationToken) ?? 0m;

        var supplierPayments = await context.PurchasePayments
            .AsNoTracking()
            .Where(p =>
                p.PaidAt >= fromDate &&
                p.PaidAt < toExclusive)
            .SumAsync(
                p => (decimal?)p.Amount,
                cancellationToken) ?? 0m;

        return new FinancialSummaryDto
        {
            From = fromDate,
            To = to,

            TotalSales = totalSales,
            SalesCount = salesCount,

            CashSales = cashSales,
            TransferSales = transferSales,
            OtherSales = otherSales,

            CostOfGoodsSold = costOfGoodsSold,
            OperatingExpenses = operatingExpenses,

            OtherIncome = otherIncome,
            Withdrawals = withdrawals,
            SupplierPayments = supplierPayments
        };
    }

    public async Task<IReadOnlyList<SalesByDayDto>> GetSalesByDayAsync(
        DateTime fromDate,
        DateTime to,
        CancellationToken cancellationToken = default)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync(cancellationToken);

        var toExclusive = to.Date.AddDays(1);

        var result = await context.Sales
            .AsNoTracking()
            .Where(s =>
                s.Status == SaleStatus.Completed &&
                s.CreatedAt >= fromDate &&
                s.CreatedAt < toExclusive)
            .GroupBy(s => s.CreatedAt.Date)
            .Select(g => new SalesByDayDto
            {
                Date = g.Key,
                TotalSales = g.Sum(s => s.Total),
                SalesCount = g.Count()
            })
            .OrderBy(x => x.Date)
            .ToListAsync(cancellationToken);

        return result;
    }

    public async Task<IReadOnlyList<PaymentMethodSummaryDto>> GetPaymentSummaryAsync(
        DateTime fromDate,
        DateTime to,
        CancellationToken cancellationToken = default)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync(cancellationToken);

        var toExclusive = to.Date.AddDays(1);

        var result = await context.SalePayments
    .AsNoTracking()
    .Join(
        context.Sales.AsNoTracking(),
        payment => payment.SaleId,
        sale => sale.Id,
        (payment, sale) => new { payment, sale })
    .Where(x =>
        x.sale.Status == SaleStatus.Completed &&
        x.sale.CreatedAt >= fromDate &&
        x.sale.CreatedAt < toExclusive)
    .GroupBy(x => x.payment.Method)
    .Select(g => new PaymentMethodSummaryDto
    {
        Method = g.Key,
        TotalAmount = g.Sum(x => x.payment.Amount),
        PaymentCount = g.Count()
    })
    .OrderBy(x => x.Method)
    .ToListAsync(cancellationToken);

        return result;
    }


    public async Task<IReadOnlyList<ProductPerformanceDto>> GetProductPerformanceAsync(
        DateTime fromDate,
        DateTime to,
        CancellationToken cancellationToken = default)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync(cancellationToken);

        var toExclusive = to.Date.AddDays(1);

        // 1. Cantidad vendida y facturación por producto.
        var productSales = await (
            from detail in context.SaleDetails.AsNoTracking()
            join sale in context.Sales.AsNoTracking()
                on detail.SaleId equals sale.Id
            where sale.Status == SaleStatus.Completed
                && sale.CreatedAt >= fromDate
                && sale.CreatedAt < toExclusive
            group detail by new
            {
                detail.ProductId,
                detail.ProductName
            }
            into g
            select new ProductPerformanceDto
            {
                ProductId = g.Key.ProductId,
                ProductName = g.Key.ProductName,
                QuantitySold = g.Sum(d => d.Quantity),
                Revenue = g.Sum(d => d.Subtotal)
            })
            .ToListAsync(cancellationToken);

        // 2. Costo FIFO de las unidades vendidas.
        var productCosts = await (
            from allocation in context.SaleDetailAllocations.AsNoTracking()
            join detail in context.SaleDetails.AsNoTracking()
                on allocation.SaleDetailId equals detail.Id
            join sale in context.Sales.AsNoTracking()
                on detail.SaleId equals sale.Id
            where sale.Status == SaleStatus.Completed
                && sale.CreatedAt >= fromDate
                && sale.CreatedAt < toExclusive
            group allocation by new
            {
                detail.ProductId,
                detail.ProductName
            }
            into g
            select new
            {
                g.Key.ProductId,
                g.Key.ProductName,
                Cost = g.Sum(a => a.Quantity * a.UnitCostPrice)
            })
            .ToListAsync(cancellationToken);

        // 3. Asociar el costo FIFO a cada producto.
        var costsByProduct = productCosts.ToDictionary(
            x => (x.ProductId, x.ProductName),
            x => x.Cost);

        foreach (var product in productSales)
        {
            if (costsByProduct.TryGetValue(
                (product.ProductId, product.ProductName),
                out var cost))
            {
                product.CostOfGoodsSold = cost;
            }
        }

        return productSales;
    }

    public async Task<IReadOnlyList<CashMovementCategorySummaryDto>>
    GetExpensesByCategoryAsync(
        DateTime fromDate,
        DateTime toDate,
        CancellationToken cancellationToken = default)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync(cancellationToken);
        var results = await context.CashMovements
                .AsNoTracking()
                .Where(movement =>
                    movement.Type == CashMovementType.Expense &&
                    movement.OccurredAt >= fromDate &&
                    movement.OccurredAt < toDate.AddDays(1))
                .GroupBy(movement => movement.Category)
                .Select(group => new CashMovementCategorySummaryDto
                {
                    Category = group.Key ?? "Sin categoría",
                    TotalAmount = group.Sum(movement => movement.Amount),
                    MovementCount = group.Count()
                })
                .ToListAsync(cancellationToken);

        return results
            .OrderByDescending(item => item.TotalAmount)
            .ToList();

    }

    public async Task<IReadOnlyList<CashMovementTypeSummaryDto>>
    GetCashMovementTypeSummaryAsync(
        DateTime fromDate,
        DateTime toDate,
        CancellationToken cancellationToken = default)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync(cancellationToken);

        return await context.CashMovements
            .AsNoTracking()
            .Where(movement =>
                movement.OccurredAt >= fromDate &&
                movement.OccurredAt < toDate.AddDays(1))
            .GroupBy(movement => movement.Type)
            .Select(group => new CashMovementTypeSummaryDto
            {
                Type = group.Key,
                TotalAmount = group.Sum(movement => movement.Amount),
                MovementCount = group.Count()
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<SupplierPaymentSummaryDto>>
    GetSupplierPaymentSummaryAsync(
        DateTime fromDate,
        DateTime toDate,
        CancellationToken cancellationToken = default)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync(cancellationToken);

        return await context.PurchasePayments
            .AsNoTracking()
            .Where(payment =>
                payment.PaidAt >= fromDate &&
                payment.PaidAt < toDate.AddDays(1))
            .GroupBy(payment => payment.PaymentMethod)
            .Select(group => new SupplierPaymentSummaryDto
            {
                Method = group.Key,
                TotalAmount = group.Sum(payment => payment.Amount),
                PaymentCount = group.Count()
            })
            .ToListAsync(cancellationToken);
    }


    public async Task<IReadOnlyList<LowStockProductDto>>
        GetLowStockProductsAsync(
            CancellationToken cancellationToken = default)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync(cancellationToken);

        var results = await context.Products
            .AsNoTracking()
            .Where(product =>
                product.IsActive &&
                product.Stock <= product.MinimumStock)
            .Select(product => new LowStockProductDto
            {
                ProductId = product.Id,
                ProductName = product.Name,
                Stock = product.Stock,
                MinimumStock = product.MinimumStock,
                CategoryName = product.Category != null
                    ? product.Category.Name
                    : null
            })
            .ToListAsync(cancellationToken);

        // Ordenamos en memoria para evitar el ORDER BY decimal de SQLite.
        return results
            .OrderBy(product => product.Stock)
            .ThenBy(product => product.ProductName)
            .ToList();
    }

    public async Task<IReadOnlyList<InventoryValuationDto>>
    GetInventoryValuationAsync(
        CancellationToken cancellationToken = default)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync(cancellationToken);

        var products = await context.Products
            .AsNoTracking()
            .Select(product => new
            {
                product.Id,
                product.Name,
                product.Stock
            })
            .ToListAsync(cancellationToken);

        var layerValues = await context.InventoryLayers
            .AsNoTracking()
            .Where(layer => layer.RemainingQuantity > 0)
            .GroupBy(layer => layer.ProductId)
            .Select(group => new
            {
                ProductId = group.Key,
                InventoryValue = group.Sum(layer =>
                    layer.RemainingQuantity * layer.UnitCostPrice)
            })
            .ToListAsync(cancellationToken);

        var valuesByProduct = layerValues.ToDictionary(
            item => item.ProductId,
            item => item.InventoryValue);

        return products
            .Select(product => new InventoryValuationDto
            {
                ProductId = product.Id,
                ProductName = product.Name,
                StockQuantity = product.Stock,
                InventoryValue = valuesByProduct.GetValueOrDefault(
                    product.Id, 0m)
            })
            .OrderByDescending(item => item.InventoryValue)
            .ToList();
    }


    public async Task<IReadOnlyList<ProductMarginDto>>
        GetProductMarginsAsync(
            CancellationToken cancellationToken = default)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync(cancellationToken);

        var results = await context.Products
            .AsNoTracking()
            .Where(product => product.IsActive)
            .Select(product => new ProductMarginDto
            {
                ProductId = product.Id,
                ProductName = product.Name,
                CostPrice = product.CostPrice,
                SalePrice = product.SalePrice,
                GrossMargin = product.SalePrice - product.CostPrice,
                GrossMarginPercentage = product.SalePrice > 0
                    ? (product.SalePrice - product.CostPrice)
                        / product.SalePrice * 100m
                    : 0m
            })
            .ToListAsync(cancellationToken);

        return results
            .OrderByDescending(product => product.GrossMarginPercentage)
            .ThenByDescending(product => product.GrossMargin)
            .ToList();
    }

}
