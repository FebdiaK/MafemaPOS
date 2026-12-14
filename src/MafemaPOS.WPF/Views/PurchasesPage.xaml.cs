using MafemaPOS.WPF.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace MafemaPOS.WPF.Views;

public partial class PurchasesPage : Page
{
    private readonly PurchasesViewModel _viewModel;
    private readonly Action? _onBackToSales;

    public PurchasesPage(
        PurchasesViewModel viewModel,
        Action? onBackToSales = null)
    {
        InitializeComponent();

        _viewModel = viewModel;
        _onBackToSales = onBackToSales;
        DataContext = _viewModel;

        Loaded += PurchasesPage_Loaded;
    }

    private async void PurchasesPage_Loaded(
        object sender,
        RoutedEventArgs e)
    {
        await _viewModel.LoadDataAsync();
    }

    private void BackToSales_Click(object sender, RoutedEventArgs e)
    {
        _onBackToSales?.Invoke();
    }
}