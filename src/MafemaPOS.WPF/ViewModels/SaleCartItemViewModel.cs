
using CommunityToolkit.Mvvm.ComponentModel;
using MafemaPOS.Application.Products;

namespace MafemaPOS.WPF.ViewModels;

public partial class SaleCartItemViewModel : ObservableObject
{
    public int ProductId { get; }
    public string ProductName { get; }
    public decimal UnitPrice { get; }
    public decimal UnitCostPrice { get; }
    public decimal UnitProfit => UnitPrice - UnitCostPrice;
    public decimal AvailableStock { get; }

    [ObservableProperty]
    private decimal quantity = 1;

    public decimal Subtotal =>
        decimal.Round(Quantity * UnitPrice, 2);

    public decimal EstimatedProfit =>
        decimal.Round(Quantity * UnitProfit, 2);

    public SaleCartItemViewModel(ProductDto product)
    {
        ProductId = product.Id;
        ProductName = product.Name;
        UnitPrice = product.SalePrice;
        UnitCostPrice = product.CostPrice;
        AvailableStock = product.Stock;
    }

    partial void OnQuantityChanged(decimal value)
    {
        OnPropertyChanged(nameof(Subtotal));
        OnPropertyChanged(nameof(EstimatedProfit));
    }
}
