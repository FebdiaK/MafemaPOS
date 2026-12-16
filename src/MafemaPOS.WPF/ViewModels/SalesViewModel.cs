
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MafemaPOS.Application.Products;
using MafemaPOS.Application.Sales;
using MafemaPOS.Domain.Enums;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;

namespace MafemaPOS.WPF.ViewModels;

public partial class SalesViewModel : ObservableObject
{
    // ==================================================
    // DEPENDENCIAS Y CAMPOS PRIVADOS
    // ==================================================

    private readonly IProductService _productService;
    private readonly ISaleService _saleService;

    private CancellationTokenSource? _searchCancellationTokenSource;
    private int _productSearchVersion;
    private bool _isProcessingBarcode;

    // ==================================================
    // COLECCIONES
    // ==================================================

    public ObservableCollection<ProductDto> Products { get; } = new();

    public ObservableCollection<SaleCartItemViewModel> Cart { get; } = new();

    // ==================================================
    // PROPIEDADES OBSERVABLES
    // ==================================================

    [ObservableProperty]
    private string searchText = string.Empty;

    [ObservableProperty]
    private string cashAmountText = "0";

    [ObservableProperty]
    private string transferAmountText = "0";

    [ObservableProperty]
    private string otherAmountText = "0";

    [ObservableProperty]
    private string feedbackMessage = string.Empty;

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private ProductSearchMode searchMode = ProductSearchMode.All;

    // ==================================================
    // PROPIEDADES CALCULADAS
    // ==================================================

    public bool IsAllSearchMode =>
        SearchMode == ProductSearchMode.All;

    public bool IsNameSearchMode =>
        SearchMode == ProductSearchMode.Name;

    public bool IsBarcodeSearchMode =>
        SearchMode == ProductSearchMode.Barcode;

    public decimal SaleTotal =>
        Cart.Sum(item => item.Subtotal);

    public decimal PaymentTotal =>
        GetPaymentAmount(CashAmountText)
        + GetPaymentAmount(TransferAmountText)
        + GetPaymentAmount(OtherAmountText);

    public decimal RemainingAmount =>
        SaleTotal - PaymentTotal;

    public decimal EstimatedProfit =>
       Cart.Sum(item => item.EstimatedProfit);

    // ==================================================
    // CONSTRUCTOR
    // ==================================================

    public SalesViewModel(
        IProductService productService,
        ISaleService saleService)
    {
        _productService = productService;
        _saleService = saleService;

        Cart.CollectionChanged += OnCartCollectionChanged;
    }

    // ==================================================
    // BÚSQUEDA DE PRODUCTOS
    // ==================================================

    partial void OnSearchTextChanged(string value)
    {
        _ = SearchProductsWithDebounceAsync(value);
    }

    partial void OnSearchModeChanged(ProductSearchMode value)
    {
        OnPropertyChanged(nameof(IsAllSearchMode));
        OnPropertyChanged(nameof(IsNameSearchMode));
        OnPropertyChanged(nameof(IsBarcodeSearchMode));

        _ = SearchProductsWithDebounceAsync(SearchText);
    }

    private async Task SearchProductsWithDebounceAsync(string searchText)
    {
        _searchCancellationTokenSource?.Cancel();
        _searchCancellationTokenSource?.Dispose();

        var cancellationTokenSource = new CancellationTokenSource();

        _searchCancellationTokenSource = cancellationTokenSource;

        int requestVersion = ++_productSearchVersion;

        try
        {
            // Espera 250 ms desde la última modificación del texto.
            await Task.Delay(250, cancellationTokenSource.Token);

            var products = await _productService.GetAllAsync(
                searchText,
                includeInactive: false,
                searchMode: SearchMode,
                includeOutOfStock: false);

            // Descarta resultados de búsquedas anteriores.
            if (cancellationTokenSource.IsCancellationRequested ||
                requestVersion != _productSearchVersion)
            {
                return;
            }

            Products.Clear();

            foreach (var product in products)
            {
                Products.Add(product);
            }

            FeedbackMessage = Products.Count == 0
                ? "No se encontraron productos."
                : string.Empty;
        }
        catch (OperationCanceledException)
        {
            // Es normal: el usuario siguió escribiendo.
        }
        catch (Exception ex)
        {
            if (!cancellationTokenSource.IsCancellationRequested &&
                requestVersion == _productSearchVersion)
            {
                FeedbackMessage =
                    $"Error al buscar productos: {ex.Message}";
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

    private void ChangeSearchMode(ProductSearchMode mode)
    {
        if (SearchMode == mode)
        {
            OnPropertyChanged(nameof(IsAllSearchMode));
            OnPropertyChanged(nameof(IsNameSearchMode));
            OnPropertyChanged(nameof(IsBarcodeSearchMode));
            return;
        }

        SearchMode = mode;
    }

    [RelayCommand]
    private void SearchAll()
    {
        ChangeSearchMode(ProductSearchMode.All);
    }

    [RelayCommand]
    private void SearchByName()
    {
        ChangeSearchMode(ProductSearchMode.Name);
    }

    [RelayCommand]
    private void SearchByBarcode()
    {
        ChangeSearchMode(ProductSearchMode.Barcode);
    }

    [RelayCommand]
    public async Task LoadProductsAsync()
    {
        // Cancela cualquier búsqueda dinámica pendiente.
        _searchCancellationTokenSource?.Cancel();
        _searchCancellationTokenSource?.Dispose();
        _searchCancellationTokenSource = null;

        int requestVersion = ++_productSearchVersion;

        try
        {
            IsBusy = true;

            var products = await _productService.GetAllAsync(
                SearchText,
                includeInactive: false,
                searchMode: SearchMode,
                includeOutOfStock: false);

            // Evita que una consulta anterior sobrescriba resultados nuevos.
            if (requestVersion != _productSearchVersion)
                return;

            Products.Clear();

            foreach (var product in products)
            {
                Products.Add(product);
            }

            FeedbackMessage = Products.Count == 0
                ? "No se encontraron productos."
                : string.Empty;
        }
        catch (Exception ex)
        {
            if (requestVersion == _productSearchVersion)
            {
                FeedbackMessage =
                    $"Error al cargar los productos: {ex.Message}";
            }
        }
        finally
        {
            IsBusy = false;
        }
    }

    public async Task ProcessBarcodeAsync()
    {
        string barcode = SearchText.Trim();

        if (string.IsNullOrWhiteSpace(barcode) || _isProcessingBarcode)
            return;

        _isProcessingBarcode = true;

        // Cancela la búsqueda dinámica que pudo iniciarse mientras el lector estaba escribiendo el código.
        _searchCancellationTokenSource?.Cancel();
        _searchCancellationTokenSource?.Dispose();
        _searchCancellationTokenSource = null;

        // Invalida cualquier resultado de búsqueda anterior.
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
            }
            else if (product.Stock <= 0)
            {
                FeedbackMessage = "El producto no tiene stock disponible.";
            }
            else
            {
                AddProduct(product);
            }
        }
        catch (Exception ex)
        {
            FeedbackMessage =
                $"Error al procesar el código de barras: {ex.Message}";
        }
        finally
        {
            SearchText = string.Empty;
            _isProcessingBarcode = false;
        }
    }

    // ==================================================
    // GESTIÓN DEL CARRITO
    // ==================================================

    [RelayCommand]
    private void AddProduct(ProductDto? product)
    {
        if (product == null)
            return;

        if (product.Stock <= 0)
        {
            FeedbackMessage = "El producto no tiene stock disponible.";
            return;
        }

        var existingItem = Cart.FirstOrDefault(
            item => item.ProductId == product.Id);

        if (existingItem != null)
        {
            if (existingItem.Quantity + 1 > existingItem.AvailableStock)
            {
                FeedbackMessage = "No hay suficiente stock disponible.";
                return;
            }

            existingItem.Quantity++;
        }
        else
        {
            var item = new SaleCartItemViewModel(product);

            item.PropertyChanged += OnCartItemPropertyChanged;

            Cart.Add(item);
        }

        FeedbackMessage = string.Empty;

        OnPropertyChanged(nameof(SaleTotal));
        OnPropertyChanged(nameof(RemainingAmount));
        OnPropertyChanged(nameof(EstimatedProfit));
    }

    [RelayCommand]
    private void RemoveCartItem(SaleCartItemViewModel item)
    {
        if (item == null)
            return;

        item.PropertyChanged -= OnCartItemPropertyChanged;

        Cart.Remove(item);

        OnPropertyChanged(nameof(SaleTotal));
        OnPropertyChanged(nameof(RemainingAmount));
    }

    [RelayCommand]
    private void ClearCart()
    {
        foreach (var item in Cart)
        {
            item.PropertyChanged -= OnCartItemPropertyChanged;
        }

        Cart.Clear();

        CashAmountText = "0";
        TransferAmountText = "0";
        OtherAmountText = "0";

        FeedbackMessage = string.Empty;

        OnPropertyChanged(nameof(SaleTotal));
        OnPropertyChanged(nameof(PaymentTotal));
        OnPropertyChanged(nameof(RemainingAmount));
    }

    [RelayCommand]
    private void IncreaseQuantity(SaleCartItemViewModel? item)
    {
        if (item == null)
            return;

        if (item.Quantity + 1 > item.AvailableStock)
        {
            FeedbackMessage = "No hay suficiente stock disponible.";
            return;
        }

        item.Quantity += 1;
        FeedbackMessage = string.Empty;

        OnPropertyChanged(nameof(SaleTotal));
        OnPropertyChanged(nameof(EstimatedProfit));
        OnPropertyChanged(nameof(RemainingAmount));
    }

    [RelayCommand]
    private void DecreaseQuantity(SaleCartItemViewModel? item)
    {
        if (item == null)
            return;

        if (item.Quantity <= 1)
        {
            RemoveCartItem(item);
            return;
        }

        item.Quantity -= 1;
        FeedbackMessage = string.Empty;

        OnPropertyChanged(nameof(SaleTotal));
        OnPropertyChanged(nameof(EstimatedProfit));
        OnPropertyChanged(nameof(RemainingAmount));
    }

    // ==================================================
    // GESTIÓN DE PAGOS
    // ==================================================

    private decimal GetPaymentAmount(string value)
    {
        if (decimal.TryParse(
            value,
            NumberStyles.Number,
            CultureInfo.CurrentCulture,
            out decimal amount))
        {
            return amount;
        }

        return 0;
    }

    private bool TryBuildPayments(
        out List<SalePaymentFormDto> payments)
    {
        payments = new List<SalePaymentFormDto>();

        if (!TryAddPayment(CashAmountText, PaymentMethod.Cash, payments))
            return false;

        if (!TryAddPayment(TransferAmountText, PaymentMethod.Transfer, payments))
            return false;

        if (!TryAddPayment(OtherAmountText, PaymentMethod.Other, payments))
            return false;

        return payments.Count > 0;
    }

    private bool TryAddPayment(
        string value,
        PaymentMethod method,
        List<SalePaymentFormDto> payments)
    {
        if (!decimal.TryParse(
            value,
            NumberStyles.Number,
            CultureInfo.CurrentCulture,
            out decimal amount))
        {
            FeedbackMessage =
                "Ingresá importes válidos para los medios de pago.";

            return false;
        }

        if (amount < 0)
        {
            FeedbackMessage =
                "Los importes no pueden ser negativos.";

            return false;
        }

        if (amount != decimal.Round(amount, 2))
        {
            FeedbackMessage =
                "Los importes admiten hasta dos decimales.";

            return false;
        }

        if (amount > 0)
        {
            payments.Add(new SalePaymentFormDto
            {
                Method = method,
                Amount = amount
            });
        }

        return true;
    }

    // ==================================================
    // REGISTRO DE VENTAS
    // ==================================================

    [RelayCommand]
    private async Task RegisterSaleAsync()
    {
        if (Cart.Count == 0)
        {
            FeedbackMessage =
                "Agregá al menos un producto al carrito.";

            return;
        }

        foreach (var item in Cart)
        {
            if (item.Quantity <= 0)
            {
                FeedbackMessage =
                    $"La cantidad de '{item.ProductName}' debe ser mayor a cero.";

                return;
            }

            if (item.Quantity > item.AvailableStock)
            {
                FeedbackMessage =
                    $"Stock insuficiente para '{item.ProductName}'.";

                return;
            }

            if (item.Quantity != decimal.Round(item.Quantity, 3))
            {
                FeedbackMessage =
                    "Las cantidades admiten hasta tres decimales.";

                return;
            }
        }

        if (!TryBuildPayments(out var payments))
            return;

        if (payments.Sum(p => p.Amount) != SaleTotal)
        {
            FeedbackMessage =
                $"El importe de los pagos debe coincidir con el total. " +
                $"Pendiente: {RemainingAmount:C}.";

            return;
        }

        try
        {
            IsBusy = true;

            var form = new SaleFormDto
            {
                Details = Cart.Select(item =>
                    new SaleDetailFormDto
                    {
                        ProductId = item.ProductId,
                        Quantity = item.Quantity
                    }).ToList(),

                Payments = payments
            };

            var result = await _saleService.RegisterAsync(form);

            if (!result.Succeeded)
            {
                FeedbackMessage = result.ErrorMessage
                    ?? "No se pudo registrar la venta.";

                return;
            }

            int saleId = result.SaleId!.Value;

            ClearCart();

            FeedbackMessage =
                $"Venta #{saleId} registrada correctamente.";

            await LoadProductsAsync();
        }
        catch (Exception ex)
        {
            FeedbackMessage =
                $"Error al registrar la venta: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    // ==================================================
    // ACTUALIZACIÓN DE PROPIEDADES
    // ==================================================

    private void OnCartCollectionChanged(
        object? sender,
        NotifyCollectionChangedEventArgs e)
    {
        OnPropertyChanged(nameof(SaleTotal));
        OnPropertyChanged(nameof(EstimatedProfit));
        OnPropertyChanged(nameof(RemainingAmount));
    }

    private void OnCartItemPropertyChanged(
        object? sender,
        PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(SaleCartItemViewModel.Quantity))
        {
            OnPropertyChanged(nameof(SaleTotal));
            OnPropertyChanged(nameof(EstimatedProfit));
            OnPropertyChanged(nameof(RemainingAmount));
        }
    }

    partial void OnCashAmountTextChanged(string value)
    {
        OnPropertyChanged(nameof(PaymentTotal));
        OnPropertyChanged(nameof(RemainingAmount));
    }

    partial void OnTransferAmountTextChanged(string value)
    {
        OnPropertyChanged(nameof(PaymentTotal));
        OnPropertyChanged(nameof(RemainingAmount));
    }

    partial void OnOtherAmountTextChanged(string value)
    {
        OnPropertyChanged(nameof(PaymentTotal));
        OnPropertyChanged(nameof(RemainingAmount));
    }
}
