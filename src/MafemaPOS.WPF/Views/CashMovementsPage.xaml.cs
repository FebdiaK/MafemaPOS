using MafemaPOS.WPF.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace MafemaPOS.WPF.Views;

public partial class CashMovementsPage : Page
{
    private readonly CashMovementsViewModel _viewModel;
    private readonly Action? _onBackToSales;

    public CashMovementsPage(
        CashMovementsViewModel viewModel,
        Action? onBackToSales = null)
    {
        InitializeComponent();

        _viewModel = viewModel;
        _onBackToSales = onBackToSales;
        DataContext = _viewModel;

        Loaded += CashMovementsPage_Loaded;
    }

    private async void CashMovementsPage_Loaded(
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