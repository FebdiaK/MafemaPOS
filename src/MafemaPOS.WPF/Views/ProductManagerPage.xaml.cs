
using MafemaPOS.Application.Categories;
using MafemaPOS.WPF.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using System.Windows.Controls;

namespace MafemaPOS.WPF.Views;

public partial class ProductManagerPage : Page
{
    private readonly ProductsViewModel _viewModel;
    private readonly CategoriesViewModel _categoriesViewModel;
    private readonly Action? _onBackToSales;

    public ProductManagerPage(
        ProductsViewModel viewModel,
        IServiceProvider serviceProvider,
        Action<Page> showPage,
        Action? onBackToSales = null)
    {
        InitializeComponent();

        _viewModel = viewModel;
        _onBackToSales = onBackToSales;

        _categoriesViewModel =
            serviceProvider.GetRequiredService<CategoriesViewModel>();

        DataContext = _viewModel;

        // El formulario de categorías tiene su propio ViewModel.
        CategoryFormOverlay.DataContext = _categoriesViewModel;

        _categoriesViewModel.CategoriesChanged += OnCategoriesChanged;

        Loaded += async (_, _) =>
        {
            await _categoriesViewModel.LoadCategoriesAsync();
            await _viewModel.LoadProductsAsync();
        };

        Unloaded += (_, _) =>
        {
            _categoriesViewModel.CategoriesChanged -= OnCategoriesChanged;
        };
    }

    private void BackToSales_Click(object sender, RoutedEventArgs e)
    {
        _onBackToSales?.Invoke();
    }

    private void CategoryTree_SelectedItemChanged(
        object sender,
        RoutedPropertyChangedEventArgs<object> e)
    {
        if (e.NewValue is not CategoryTreeItemViewModel selectedCategory)
            return;

        // El ID 0 representa "Todos los productos".
        _viewModel.SelectedTreeCategoryId =
            selectedCategory.Id == 0
                ? null
                : selectedCategory.Id;
    }

    private void CreateRootCategory_Click(
        object sender,
        RoutedEventArgs e)
    {
        _categoriesViewModel.PrepareCreateRootCommand.Execute(null);
    }

    private void CreateSubcategory_Click(
        object sender,
        RoutedEventArgs e)
    {
        var category = GetCategoryFromMenuItem(sender);

        if (category is null)
            return;

        _categoriesViewModel.PrepareCreateChildCommand.Execute(category);
    }

    private void EditCategory_Click(
        object sender,
        RoutedEventArgs e)
    {
        var category = GetCategoryFromMenuItem(sender);

        if (category is null)
            return;

        _categoriesViewModel.EditCategoryCommand.Execute(category);
    }

    private void DeactivateCategory_Click(
        object sender,
        RoutedEventArgs e)
    {
        var category = GetCategoryFromMenuItem(sender);

        if (category is null)
            return;

        _categoriesViewModel.DeactivateCategoryCommand.Execute(category);
    }

    private CategoryDto? GetCategoryFromMenuItem(object sender)
    {
        if (sender is not MenuItem menuItem)
            return null;

        if (menuItem.DataContext is not CategoryTreeItemViewModel treeItem)
            return null;

        // El nodo 0 es "Todos los productos", no una categoría real.
        if (treeItem.Id == 0)
            return null;

        return _categoriesViewModel.Categories
            .FirstOrDefault(c => c.Id == treeItem.Id);
    }

    private void CloseCategoryForm_Click(
        object sender,
        RoutedEventArgs e)
    {
        _categoriesViewModel.ClearFormCommand.Execute(null);
    }

    private async void OnCategoriesChanged()
    {
        // Después de cualquier cambio volvemos a mostrar todos los productos.
        _viewModel.SelectedTreeCategoryId = null;

        await _viewModel.LoadProductsAsync();
    }
}
