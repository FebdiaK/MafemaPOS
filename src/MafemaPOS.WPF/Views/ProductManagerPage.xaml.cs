using MafemaPOS.WPF.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using System.Windows.Controls;

namespace MafemaPOS.WPF.Views;

public partial class ProductManagerPage : Page
{
    private readonly ProductsViewModel _viewModel;
    private readonly IServiceProvider _serviceProvider;
    private readonly Action? _onBackToSales;

    public ProductManagerPage(
        ProductsViewModel viewModel,
        IServiceProvider serviceProvider,
        Action? onBackToSales = null)
    {
        InitializeComponent();

        _viewModel = viewModel;
        _serviceProvider = serviceProvider;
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

        var navigationService = NavigationService;

        var page = new CategoriesPage(
            categoriesVm,
            () =>
            {
                var productsPage = new ProductManagerPage(
                    _viewModel,
                    _serviceProvider,
                    _onBackToSales);

                navigationService?.Navigate(productsPage);
            });

        navigationService?.Navigate(page);
    }

}