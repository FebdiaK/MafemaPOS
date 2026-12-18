
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MafemaPOS.Application.Products;
using MafemaPOS.Application.Purchases;
using MafemaPOS.Application.Suppliers;
using System.Collections.ObjectModel;
using System.Globalization;

namespace MafemaPOS.WPF.ViewModels;

public partial class PurchasesViewModel : ObservableObject
{
    private readonly IPurchaseService _purchaseService;
    private readonly ISupplierService _supplierService;
    private readonly IProductService _productService;

    private CancellationTokenSource? _searchCancellationTokenSource;
    private int _productSearchVersion;
    private bool _isProcessingBarcode;
    private bool _suppressProductSearchTextChanged;

    public ObservableCollection<PurchaseDto> Purchases { get; } = new();

    public ObservableCollection<SupplierDto> Suppliers { get; } = new();

    // Contiene solamente los resultados de la búsqueda actual.
    public ObservableCollection<ProductDto> Products { get; } = new();

    public ObservableCollection<PurchaseDetailDto> Details { get; } = new();

    [ObservableProperty]
    private int? selectedSupplierId;

    [ObservableProperty]
    private ProductDto? selectedProduct;

    [ObservableProperty]
    private string productSearchText = string.Empty;

    [ObservableProperty]
    private bool isProductSearchOpen;

    [ObservableProperty]
    private DateTime? receivedAt = DateTime.Today;

    [ObservableProperty]
    private string quantityText = "1";

    [ObservableProperty]
    private string unitCostPriceText = string.Empty;

    [ObservableProperty]
    private string notes = string.Empty;

    [ObservableProperty]
    private decimal total;

    [ObservableProperty]
    private string feedbackMessage = string.Empty;

    public PurchasesViewModel(
        IPurchaseService purchaseService,
        ISupplierService supplierService,
        IProductService productService)
    {
        _purchaseService = purchaseService;
        _supplierService = supplierService;
        _productService = productService;
    }

    public async Task LoadDataAsync()
    {
        try
        {
            var suppliersTask = _supplierService.GetAllAsync();
            var purchasesTask = _purchaseService.GetAllAsync();

            await Task.WhenAll(suppliersTask, purchasesTask);

            Suppliers.Clear();

            foreach (var supplier in suppliersTask.Result)
                Suppliers.Add(supplier);

            Purchases.Clear();

            foreach (var purchase in purchasesTask.Result)
                Purchases.Add(purchase);
        }
        catch (Exception)
        {
            FeedbackMessage = "No se pudieron cargar los datos de compras.";
        }
    }

    // ==================================================
    // BÚSQUEDA DE PRODUCTOS
    // ==================================================

    partial void OnProductSearchTextChanged(string value)
    {
        if (_suppressProductSearchTextChanged)
            return;

        if (SelectedProduct != null)
            SelectedProduct = null;

        _ = SearchProductsWithDebounceAsync(value);
    }

    partial void OnSelectedProductChanged(ProductDto? value)
    {
        UnitCostPriceText = value?.CostPrice.ToString(
            "0.00",
            CultureInfo.CurrentCulture) ?? string.Empty;

        if (value != null)
        {
            _suppressProductSearchTextChanged = true;
            ProductSearchText = string.Empty;
            _suppressProductSearchTextChanged = false;
        }

        IsProductSearchOpen = false;
    }

    private async Task SearchProductsWithDebounceAsync(string searchText)
    {
        _searchCancellationTokenSource?.Cancel();
        _searchCancellationTokenSource?.Dispose();
        _searchCancellationTokenSource = null;

        int requestVersion = ++_productSearchVersion;

        if (string.IsNullOrWhiteSpace(searchText))
        {
            Products.Clear();
            IsProductSearchOpen = false;
            return;
        }

        var cancellationTokenSource = new CancellationTokenSource();
        _searchCancellationTokenSource = cancellationTokenSource;

        try
        {
            await Task.Delay(250, cancellationTokenSource.Token);

            var products = await _productService.GetAllAsync(
                searchText.Trim(),
                includeInactive: false,
                searchMode: ProductSearchMode.All,
                includeOutOfStock: true);

            if (cancellationTokenSource.IsCancellationRequested ||
                requestVersion != _productSearchVersion)
            {
                return;
            }

            Products.Clear();

            foreach (var product in products)
                Products.Add(product);

            IsProductSearchOpen = Products.Count > 0;
        }
        catch (OperationCanceledException)
        {
            // Normal: el usuario siguió escribiendo.
        }
        catch (Exception)
        {
            if (!cancellationTokenSource.IsCancellationRequested &&
                requestVersion == _productSearchVersion)
            {
                FeedbackMessage = "Ocurrió un error al buscar productos.";
                IsProductSearchOpen = false;
            }
        }
        finally
        {
            if (ReferenceEquals(
                _searchCancellationTokenSource,
                cancellationTokenSource))
            {
                _searchCancellationTokenSource = null;
                cancellationTokenSource.Dispose();
            }
        }
    }


    [RelayCommand]
    private async Task ProcessBarcodeAsync()
    {
        string barcode = ProductSearchText.Trim();

        if (string.IsNullOrWhiteSpace(barcode) || _isProcessingBarcode)
            return;

        _isProcessingBarcode = true;

        _searchCancellationTokenSource?.Cancel();
        _searchCancellationTokenSource?.Dispose();
        _searchCancellationTokenSource = null;

        ++_productSearchVersion;

        try
        {
            var products = await _productService.GetAllAsync(
                barcode,
                includeInactive: false,
                searchMode: ProductSearchMode.Barcode,
                includeOutOfStock: true);

            var product = products.FirstOrDefault(p =>
                string.Equals(
                    p.Barcode,
                    barcode,
                    StringComparison.OrdinalIgnoreCase));

            if (product == null)
            {
                FeedbackMessage =
                    $"No se encontró ningún producto con el código '{barcode}'.";

                return;
            }

            SelectedProduct = product;

            _suppressProductSearchTextChanged = true;
            ProductSearchText = string.Empty;
            _suppressProductSearchTextChanged = false;

            Products.Clear();
            IsProductSearchOpen = false;

            FeedbackMessage =
                $"Producto identificado: {product.Name}. Revisá la cantidad y el costo.";
        }
        catch (Exception)
        {
            FeedbackMessage =
                "Ocurrió un error al procesar el código de barras.";
        }
        finally
        {
            _isProcessingBarcode = false;
        }
    }

    // ==================================================
    // DETALLES DE COMPRA
    // ==================================================

    [RelayCommand]
    private void AddDetail()
    {
        if (SelectedProduct is null)
        {
            FeedbackMessage = "Seleccioná un producto.";
            return;
        }

        if (!decimal.TryParse(
            QuantityText,
            NumberStyles.Number,
            CultureInfo.CurrentCulture,
            out decimal quantity) || quantity <= 0)
        {
            FeedbackMessage = "Ingresá una cantidad válida.";
            return;
        }

        if (decimal.Round(quantity, 3) != quantity)
        {
            FeedbackMessage = "La cantidad admite como máximo tres decimales.";
            return;
        }

        if (!decimal.TryParse(
            UnitCostPriceText,
            NumberStyles.Number,
            CultureInfo.CurrentCulture,
            out decimal unitCostPrice) || unitCostPrice <= 0)
        {
            FeedbackMessage = "Ingresá un costo unitario válido.";
            return;
        }

        if (decimal.Round(unitCostPrice, 2) != unitCostPrice)
        {
            FeedbackMessage = "El costo admite como máximo dos decimales.";
            return;
        }

        if (Details.Any(d => d.ProductId == SelectedProduct.Id))
        {
            FeedbackMessage = "Ese producto ya está agregado a la compra.";
            return;
        }

        decimal subtotal = decimal.Round(
            quantity * unitCostPrice,
            2,
            MidpointRounding.AwayFromZero);

        Details.Add(new PurchaseDetailDto
        {
            ProductId = SelectedProduct.Id,
            ProductName = SelectedProduct.Name,
            Quantity = quantity,
            UnitCostPrice = unitCostPrice,
            Subtotal = subtotal
        });

        RecalculateTotal();

        SelectedProduct = null;
        ProductSearchText = string.Empty;
        QuantityText = "1";
        UnitCostPriceText = string.Empty;
        FeedbackMessage = string.Empty;
    }

    [RelayCommand]
    private void RemoveDetail(PurchaseDetailDto? detail)
    {
        if (detail is null)
            return;

        Details.Remove(detail);
        RecalculateTotal();
    }

    // ==================================================
    // REGISTRO DE COMPRA
    // ==================================================

    [RelayCommand]
    private async Task SaveAsync()
    {
        try
        {
            if (!SelectedSupplierId.HasValue)
            {
                FeedbackMessage = "Seleccioná un proveedor.";
                return;
            }

            if (!ReceivedAt.HasValue)
            {
                FeedbackMessage = "Seleccioná la fecha de recepción.";
                return;
            }

            var purchase = new PurchaseFormDto
            {
                SupplierId = SelectedSupplierId.Value,
                ReceivedAt = ReceivedAt.Value,
                Notes = Notes,
                Details = Details.Select(d => new PurchaseDetailFormDto
                {
                    ProductId = d.ProductId,
                    Quantity = d.Quantity,
                    UnitCostPrice = d.UnitCostPrice
                }).ToList()
            };

            await _purchaseService.CreateAsync(purchase);

            FeedbackMessage = "Compra registrada correctamente.";

            ClearForm();
            await LoadDataAsync();
        }
        catch (InvalidOperationException ex)
        {
            FeedbackMessage = ex.Message;
        }
        catch (Exception)
        {
            FeedbackMessage = "Ocurrió un error al registrar la compra.";
        }
    }

    // ==================================================
    // LIMPIEZA
    // ==================================================

    [RelayCommand]
    private void ClearForm()
    {
        SelectedSupplierId = null;
        SelectedProduct = null;
        ProductSearchText = string.Empty;

        ReceivedAt = DateTime.Today;
        QuantityText = "1";
        UnitCostPriceText = string.Empty;
        Notes = string.Empty;

        Products.Clear();
        IsProductSearchOpen = false;

        Details.Clear();
        RecalculateTotal();
    }

    private void RecalculateTotal()
    {
        Total = Details.Sum(d => d.Subtotal);
    }

    [RelayCommand]
    private void ClearProductSearch()
    {
        _searchCancellationTokenSource?.Cancel();
        _searchCancellationTokenSource?.Dispose();
        _searchCancellationTokenSource = null;

        ++_productSearchVersion;

        _suppressProductSearchTextChanged = true;
        ProductSearchText = string.Empty;
        _suppressProductSearchTextChanged = false;

        SelectedProduct = null;
        UnitCostPriceText = string.Empty;

        Products.Clear();
        IsProductSearchOpen = false;
    }
}
