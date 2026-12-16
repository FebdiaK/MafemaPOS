using MafemaPOS.WPF.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using System.Windows.Controls;

namespace MafemaPOS.WPF.Views;

public partial class ProductManagerPage : Page
{
    private readonly ProductsViewModel _viewModel;
    private readonly IServiceProvider _serviceProvider;
    private readonly Action<Page> _showPage;
    private readonly Action? _onBackToSales;

    public ProductManagerPage(
        ProductsViewModel viewModel,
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

        Loaded += async (_, _) =>
        {
            await _viewModel.LoadProductsAsync();
        };
    }

    private void BackToSales_Click(object sender, RoutedEventArgs e)
    {
        _onBackToSales?.Invoke();
    }

    private void OpenCategories_Click(object sender, RoutedEventArgs e)
    {
        var categoriesVm =
            _serviceProvider.GetRequiredService<CategoriesViewModel>();

        var page = new CategoriesPage(
            categoriesVm,
            ReturnToProducts);

        _showPage(page);
    }

    private void ReturnToProducts()
    {
        var productsVm =
            _serviceProvider.GetRequiredService<ProductsViewModel>();

        var page = new ProductManagerPage(
            productsVm,
            _serviceProvider,
            _showPage,
            _onBackToSales);

        _showPage(page);
    }
}
