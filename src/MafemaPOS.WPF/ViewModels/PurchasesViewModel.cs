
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

    public ObservableCollection<PurchaseDto> Purchases { get; } = new();

    public ObservableCollection<SupplierDto> Suppliers { get; } = new();

    public ObservableCollection<ProductDto> Products { get; } = new();

    public ObservableCollection<PurchaseDetailDto> Details { get; } = new();

    [ObservableProperty]
    private int? selectedSupplierId;

    [ObservableProperty]
    private ProductDto? selectedProduct;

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
            var productsTask = _productService.GetAllAsync();
            var purchasesTask = _purchaseService.GetAllAsync();

            await Task.WhenAll(
                suppliersTask,
                productsTask,
                purchasesTask);

            Suppliers.Clear();

            foreach (var supplier in suppliersTask.Result)
                Suppliers.Add(supplier);

            Products.Clear();

            foreach (var product in productsTask.Result)
                Products.Add(product);

            Purchases.Clear();

            foreach (var purchase in purchasesTask.Result)
                Purchases.Add(purchase);
        }
        catch (Exception)
        {
            FeedbackMessage = "No se pudieron cargar los datos de compras.";
        }
    }

    partial void OnSelectedProductChanged(ProductDto? value)
    {
        UnitCostPriceText = value?.CostPrice.ToString(
            "0.00",
            CultureInfo.CurrentCulture) ?? string.Empty;
    }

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

    [RelayCommand]
    private void ClearForm()
    {
        SelectedSupplierId = null;
        SelectedProduct = null;
        ReceivedAt = DateTime.Today;
        QuantityText = "1";
        UnitCostPriceText = string.Empty;
        Notes = string.Empty;

        Details.Clear();
        RecalculateTotal();
    }

    private void RecalculateTotal()
    {
        Total = Details.Sum(d => d.Subtotal);
    }
}
