using MafemaPOS.WPF.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace MafemaPOS.WPF.Views;

public partial class CashRegisterPage : Page
{
    private readonly CashRegisterViewModel _viewModel;
    private readonly Action? _onBackToSales;

    public CashRegisterPage(
        CashRegisterViewModel viewModel,
        Action? onBackToSales = null)
    {
        InitializeComponent();

        _viewModel = viewModel;
        _onBackToSales = onBackToSales;
        DataContext = _viewModel;

        Loaded += CashRegisterPage_Loaded;
    }

    private async void CashRegisterPage_Loaded(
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