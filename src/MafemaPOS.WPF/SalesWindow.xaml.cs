
using MafemaPOS.WPF.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;

namespace MafemaPOS.WPF.Views;

public partial class SalesWindow : Window
{
    private readonly IServiceProvider _serviceProvider;
    private readonly SalesViewModel _viewModel;

    public SalesWindow(
        SalesViewModel viewModel,
        IServiceProvider serviceProvider
        )
    {
        InitializeComponent();

        IsVisibleChanged += (_, _) =>
        {
            if (IsVisible && SalesContentGrid.Visibility == Visibility.Visible)
                FocusProductSearch();
        };

        _viewModel = viewModel;
        _serviceProvider = serviceProvider;
        DataContext = _viewModel;
        PreviewKeyDown += SalesWindow_PreviewKeyDown;

        Loaded += async (_, _) =>
        {
            await _viewModel.LoadProductsAsync();
            FocusProductSearch();
        };
    }

    private void FocusProductSearch()
    {
        Dispatcher.BeginInvoke(
            DispatcherPriority.Input,
            new Action(() =>
            {
                ProductSearchTextBox.Focus();
                Keyboard.Focus(ProductSearchTextBox);
                ProductSearchTextBox.SelectAll();
            }));
    }

    private async void ProductSearchTextBox_PreviewKeyDown(
        object sender,
        KeyEventArgs e)
    {
        if (e.Key != Key.Enter)
            return;

        e.Handled = true;

        await _viewModel.ProcessBarcodeAsync();

        FocusProductSearch();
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

        await Dispatcher.BeginInvoke(
            DispatcherPriority.ApplicationIdle,
            new Action(() =>
            {
                ProductSearchTextBox.Focus();
                Keyboard.Focus(ProductSearchTextBox);
                ProductSearchTextBox.SelectAll();
            }));
    }

    private void SalesWindow_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        // Los atajos solo funcionan en la pantalla principal de ventas.
        if (SalesContentGrid.Visibility != Visibility.Visible ||
            ContentFrame.Visibility == Visibility.Visible)
        {
            return;
        }

        switch (e.Key)
        {
            case Key.F2:
                FocusProductSearch();
                e.Handled = true;
                break;

            case Key.F4:
                if (_viewModel.RegisterSaleCommand.CanExecute(null))
                    _viewModel.RegisterSaleCommand.Execute(null);

                e.Handled = true;
                break;

            case Key.F5:
                _viewModel.ClearCartCommand.Execute(null);
                FocusProductSearch();
                e.Handled = true;
                break;

            case Key.Escape:
                _viewModel.SearchText = string.Empty;
                FocusProductSearch();
                e.Handled = true;
                break;
        }
    }

    private void ClearProductSearch_Click(object sender, RoutedEventArgs e)
    {
        _viewModel.SearchText = string.Empty;
        FocusProductSearch();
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
