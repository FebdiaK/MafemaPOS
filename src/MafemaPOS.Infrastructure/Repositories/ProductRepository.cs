using MafemaPOS.Application.Interfaces;
using MafemaPOS.Application.Products;
using MafemaPOS.Domain.Entities;
using MafemaPOS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MafemaPOS.Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly IDbContextFactory<AppDbContext> _contextFactory;

    public ProductRepository(
        IDbContextFactory<AppDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<IReadOnlyList<Product>> GetAllAsync(
        string? searchTerm,
        bool includeInactive,
        CancellationToken cancellationToken = default,
        ProductSearchMode searchMode = ProductSearchMode.All,
        bool includeOutOfStock = true
        )
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync(cancellationToken);

        IQueryable<Product> query = context.Products
            .AsNoTracking()
            .Include(p => p.Category);

        if (!includeInactive)
        {
            query = query.Where(p => p.IsActive);
        }

        if (!includeOutOfStock)
            query = query.Where(p => p.Stock > 0);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            string term = searchTerm.Trim();

            string escapedTerm = term
                .Replace("\\", "\\\\")
                .Replace("%", "\\%")
                .Replace("_", "\\_");

            string pattern = $"%{escapedTerm}%";

            query = searchMode switch
            {
                ProductSearchMode.Name =>
                    query.Where(p =>
                        EF.Functions.Like(p.Name, pattern, "\\")),

                ProductSearchMode.Barcode =>
                    query.Where(p =>
                        p.Barcode != null &&
                        EF.Functions.Like(p.Barcode, pattern, "\\")),

                _ =>
                    query.Where(p =>
                        EF.Functions.Like(p.Name, pattern, "\\") ||
                        (p.Barcode != null &&
                         EF.Functions.Like(p.Barcode, pattern, "\\")))
            };
        }

        return await query
            .OrderBy(p => p.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<Product?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync(cancellationToken);

        return await context.Products
            .FirstOrDefaultAsync(
                p => p.Id == id,
                cancellationToken);
    }

    public async Task<bool> BarcodeExistsAsync(
        string barcode,
        int? excludedProductId = null,
        CancellationToken cancellationToken = default)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync(cancellationToken);

        return await context.Products.AnyAsync(
            p => p.Barcode == barcode &&
                 (!excludedProductId.HasValue ||
                  p.Id != excludedProductId.Value),
            cancellationToken);
    }

    public async Task AddAsync(
        Product product,
        CancellationToken cancellationToken = default)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync(cancellationToken);

        await context.Products.AddAsync(product, cancellationToken);

        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(
        Product product,
        CancellationToken cancellationToken = default)
    {
        await using var context =
            await _contextFactory.CreateDbContextAsync(cancellationToken);

        context.Products.Update(product);

        await context.SaveChangesAsync(cancellationToken);
    }
}