using MafemaPOS.WPF.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using System.Windows.Controls;

namespace MafemaPOS.WPF.Views;

public partial class SalesWindow : Window
{
    private readonly IServiceProvider _serviceProvider;
    private readonly SalesViewModel _viewModel;

    public SalesWindow(
        SalesViewModel viewModel,
        IServiceProvider serviceProvider)
    {
        InitializeComponent();

        _viewModel = viewModel;
        _serviceProvider = serviceProvider;
        DataContext = _viewModel;

        Loaded += async (_, _) =>
        {
            await _viewModel.LoadProductsAsync();
        };
    }

    private void ShowPage(Page page)
    {
        SalesContentGrid.Visibility = Visibility.Collapsed;
        ContentFrame.Content = page;
        ContentFrame.Visibility = Visibility.Visible;
    }

    private async void ReturnToSalesAsync()
    {
        ContentFrame.Content = null;
        ContentFrame.Visibility = Visibility.Collapsed;
        SalesContentGrid.Visibility = Visibility.Visible;

        await _viewModel.LoadProductsAsync();
    }

    private void OpenProducts_Click(object sender, RoutedEventArgs e)
    {
        var productsVm = _serviceProvider.GetRequiredService<ProductsViewModel>();
        var page = new ProductManagerPage(productsVm, ReturnToSalesAsync);
        ShowPage(page);
    }

    private void OpenCategories_Click(object sender, RoutedEventArgs e)
    {
        var categoriesVm = _serviceProvider.GetRequiredService<CategoriesViewModel>();
        var page = new CategoriesPage(categoriesVm, ReturnToSalesAsync);
        ShowPage(page);
    }

    private void OpenSuppliers_Click(object sender, RoutedEventArgs e)
    {
        var suppliersVm = _serviceProvider.GetRequiredService<SuppliersViewModel>();
        var page = new SuppliersPage(suppliersVm, ReturnToSalesAsync);
        ShowPage(page);
    }

    private void OpenSalesHistoryWindow_Click(object sender, RoutedEventArgs e)
    {
        var historyVm = _serviceProvider.GetRequiredService<SalesHistoryViewModel>();
        var page = new SalesHistoryPage(historyVm, ReturnToSalesAsync);
        ShowPage(page);
    }

    private void OpenPurchasesWindow_Click(object sender, RoutedEventArgs e)
    {
        var purchasesVm = _serviceProvider.GetRequiredService<PurchasesViewModel>();
        var page = new PurchasesPage(purchasesVm, ReturnToSalesAsync);
        ShowPage(page);
    }

    private void OpenCashMovementsWindow_Click(object sender, RoutedEventArgs e)
    {
        var movementsVm = _serviceProvider.GetRequiredService<CashMovementsViewModel>();
        var page = new CashMovementsPage(movementsVm, ReturnToSalesAsync);
        ShowPage(page);
    }

    private void OpenPurchasePaymentsWindow_Click(object sender, RoutedEventArgs e)
    {
        var paymentsVm = _serviceProvider.GetRequiredService<PurchasePaymentsViewModel>();
        var page = new PurchasePaymentsPage(paymentsVm, ReturnToSalesAsync);
        ShowPage(page);
    }

    private void CashRegisterButton_Click(object sender, RoutedEventArgs e)
    {
        var cashVm = _serviceProvider.GetRequiredService<CashRegisterViewModel>();
        var page = new CashRegisterPage(cashVm, ReturnToSalesAsync);
        ShowPage(page);
    }

    private void ReportsButton_Click(object sender, RoutedEventArgs e)
    {
        var reportsVm = _serviceProvider.GetRequiredService<ReportsViewModel>();
        var page = new ReportsPage(reportsVm, ReturnToSalesAsync);
        ShowPage(page);
    }
}