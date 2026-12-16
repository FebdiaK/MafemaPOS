
using MafemaPOS.WPF.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using System.Windows.Controls;

namespace MafemaPOS.WPF.Views;

public partial class CashRegisterPage : Page
{
    private readonly CashRegisterViewModel _viewModel;
    private readonly IServiceProvider _serviceProvider;
    private readonly Action<Page> _showPage;
    private readonly Action? _onBackToSales;

    public CashRegisterPage(
        CashRegisterViewModel viewModel,
        IServiceProvider serviceProvider,
        Action<Page> showPage,
        Action? onBackToSales = null)
    {
        InitializeComponent();

        _viewModel = viewModel;
        _serviceProvider = serviceProvider;
        _showPage = showPage;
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

    private void OpenCashMovements_Click(
        object sender,
        RoutedEventArgs e)
    {
        var movementsVm =
            _serviceProvider.GetRequiredService<CashMovementsViewModel>();

        var page = new CashMovementsPage(
            movementsVm,
            ReturnToCashRegister);

        _showPage(page);
    }

    private void ReturnToCashRegister()
    {
        var cashVm =
            _serviceProvider.GetRequiredService<CashRegisterViewModel>();

        var page = new CashRegisterPage(
            cashVm,
            _serviceProvider,
            _showPage,
            _onBackToSales);

        _showPage(page);
    }
}
