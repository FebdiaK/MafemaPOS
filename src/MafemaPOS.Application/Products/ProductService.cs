using MafemaPOS.Application.Interfaces;
using MafemaPOS.Domain.Entities;

namespace MafemaPOS.Application.Products;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;

    public ProductService(
    IProductRepository productRepository,
    ICategoryRepository categoryRepository)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
    }

    public async Task<IReadOnlyList<ProductDto>> GetAllAsync(
        string? searchTerm = null,
        bool includeInactive = false,
        CancellationToken cancellationToken = default,
        ProductSearchMode searchMode = ProductSearchMode.All,
        bool includeOutOfStock = true)
    {
        var products = await _productRepository.GetAllAsync(
            searchTerm,
            includeInactive,
            cancellationToken,
            searchMode,
            includeOutOfStock);

        return products.Select(p => new ProductDto
        {
            Id = p.Id,
            Name = p.Name,
            Barcode = p.Barcode,
            CostPrice = p.CostPrice,
            SalePrice = p.SalePrice,
            Stock = p.Stock,
            MinimumStock = p.MinimumStock,
            IsActive = p.IsActive,
            CategoryId = p.CategoryId,
            CategoryName = p.Category?.Name
        }).ToList();
    }

    public async Task CreateAsync(
        ProductFormDto input,
        CancellationToken cancellationToken = default)
    {
        Validate(input);

        string? barcode = NormalizeBarcode(input.Barcode);

        if (barcode is not null &&
            await _productRepository.BarcodeExistsAsync(
                barcode,
                cancellationToken: cancellationToken))
        {
            throw new InvalidOperationException(
                "Ya existe un producto con ese código de barras.");
        }

        await ValidateCategoryAsync(
            input.CategoryId,
            cancellationToken);

        var product = new Product
        {
            Name = input.Name.Trim(),
            Barcode = barcode,
            CostPrice = input.CostPrice,
            SalePrice = input.SalePrice,
            Stock = input.Stock,
            MinimumStock = input.MinimumStock,
            IsActive = true,
            CategoryId = input.CategoryId,
        };

        // Generar la capa FIFO correspondiente al stock inicial.
        if (input.Stock > 0)
        {
            var initialLayer = new InventoryLayer
            {
                CreatedAt = DateTime.Now,
                InitialQuantity = input.Stock,
                RemainingQuantity = input.Stock,
                UnitCostPrice = input.CostPrice
            };

            product.InventoryLayers.Add(initialLayer);
        }

        await _productRepository.AddAsync(
            product,
            cancellationToken);
    }

    public async Task UpdateAsync(
        int id,
        ProductFormDto input,
        CancellationToken cancellationToken = default)
    {
        Validate(input);

        var product = await _productRepository.GetByIdAsync(
            id,
            cancellationToken);

        if (product is null)
        {
            throw new InvalidOperationException(
                "El producto que intentás modificar no existe.");
        }

        if (!product.IsActive)
        {
            throw new InvalidOperationException(
                "No se puede modificar un producto desactivado.");
        }

        string? barcode = NormalizeBarcode(input.Barcode);

        if (barcode is not null &&
            await _productRepository.BarcodeExistsAsync(
                barcode,
                id,
                cancellationToken))
        {
            throw new InvalidOperationException(
                "Ya existe otro producto con ese código de barras.");
        }

        if (product.CategoryId != input.CategoryId)
        {
            await ValidateCategoryAsync(
                input.CategoryId,
                cancellationToken);
        }

        product.Name = input.Name.Trim();
        product.Barcode = barcode;  // CostPrice y Stock no se modifican desde la edición. ; Su actualización se realizará mediante movimientos de inventario
        product.SalePrice = input.SalePrice;
        product.MinimumStock = input.MinimumStock;
        product.CategoryId = input.CategoryId;

        await _productRepository.UpdateAsync(
            product,
            cancellationToken);
    }

    public async Task DeactivateAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var product = await _productRepository.GetByIdAsync(
            id,
            cancellationToken);

        if (product is null)
        {
            throw new InvalidOperationException(
                "El producto no existe.");
        }

        if (!product.IsActive)
        {
            throw new InvalidOperationException(
                "El producto ya está desactivado.");
        }

        product.IsActive = false;

        await _productRepository.UpdateAsync(
            product,
            cancellationToken);
    }

    private static void Validate(ProductFormDto input)
    {
        if (string.IsNullOrWhiteSpace(input.Name))
        {
            throw new InvalidOperationException(
                "El nombre del producto es obligatorio.");
        }

        if (input.Name.Trim().Length > 150)
        {
            throw new InvalidOperationException(
                "El nombre no puede superar los 150 caracteres.");
        }

        if (input.Barcode?.Trim().Length > 50)
        {
            throw new InvalidOperationException(
                "El código de barras no puede superar los 50 caracteres.");
        }

        if (input.CostPrice < 0 ||
            input.SalePrice < 0 ||
            input.Stock < 0 ||
            input.MinimumStock < 0)
        {
            throw new InvalidOperationException(
                "Los valores numéricos no pueden ser negativos.");
        }
    }

    private static string? NormalizeBarcode(string? barcode)
    {
        if (string.IsNullOrWhiteSpace(barcode))
        {
            return null;
        }

        return barcode.Trim();
    }
    private async Task ValidateCategoryAsync(
    int? categoryId,
    CancellationToken cancellationToken)
    {
        if (!categoryId.HasValue)
            return;

        var category = await _categoryRepository.GetByIdAsync(
            categoryId.Value,
            cancellationToken);

        if (category is null)
        {
            throw new InvalidOperationException(
                "La categoría seleccionada no existe.");
        }

        if (!category.IsActive)
        {
            throw new InvalidOperationException(
                "No se pueden asignar categorías inactivas a productos.");
        }
    }

}