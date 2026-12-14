using MafemaPOS.WPF.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace MafemaPOS.WPF.Views;

public partial class SalesHistoryPage : Page
{
    private readonly SalesHistoryViewModel _viewModel;
    private readonly Action? _onBackToSales;

    public SalesHistoryPage(
        SalesHistoryViewModel viewModel,
        Action? onBackToSales = null)
    {
        InitializeComponent();

        _viewModel = viewModel;
        _onBackToSales = onBackToSales;
        DataContext = _viewModel;

        Loaded += SalesHistoryPage_Loaded;
    }

    private async void SalesHistoryPage_Loaded(
        object sender,
        RoutedEventArgs e)
    {
        await _viewModel.LoadSalesCommand.ExecuteAsync(null);
    }

    private void BackToSales_Click(object sender, RoutedEventArgs e)
    {
        _onBackToSales?.Invoke();
    }
}