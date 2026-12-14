using MafemaPOS.WPF.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace MafemaPOS.WPF.Views;

public partial class PurchasePaymentsPage : Page
{
    private readonly PurchasePaymentsViewModel _viewModel;
    private readonly Action? _onBackToSales;

    public PurchasePaymentsPage(
        PurchasePaymentsViewModel viewModel,
        Action? onBackToSales = null)
    {
        InitializeComponent();

        _viewModel = viewModel;
        _onBackToSales = onBackToSales;
        DataContext = _viewModel;

        Loaded += PurchasePaymentsPage_Loaded;
    }

    private async void PurchasePaymentsPage_Loaded(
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