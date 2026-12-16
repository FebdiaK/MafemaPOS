using MafemaPOS.WPF.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using System.Windows.Controls;

namespace MafemaPOS.WPF.Views;

public partial class PurchasesPage : Page
{
    private readonly PurchasesViewModel _viewModel;
    private readonly IServiceProvider _serviceProvider;
    private readonly Action<Page> _showPage;
    private readonly Action? _onBackToSales;

    public PurchasesPage(
        PurchasesViewModel viewModel,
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

    private void OpenSuppliers_Click(object sender, RoutedEventArgs e)
    {
        var suppliersVm =
            _serviceProvider.GetRequiredService<SuppliersViewModel>();

        var page = new SuppliersPage(
            suppliersVm,
            ReturnToPurchases);

        _showPage(page);
    }

    private void OpenPurchasePayments_Click(
        object sender,
        RoutedEventArgs e)
    {
        var paymentsVm =
            _serviceProvider.GetRequiredService<PurchasePaymentsViewModel>();

        var page = new PurchasePaymentsPage(
            paymentsVm,
            ReturnToPurchases);

        _showPage(page);
    }

    private void ReturnToPurchases()
    {
        var purchasesVm =
            _serviceProvider.GetRequiredService<PurchasesViewModel>();

        var page = new PurchasesPage(
            purchasesVm,
            _serviceProvider,
            _showPage,
            _onBackToSales);

        _showPage(page);
    }
}