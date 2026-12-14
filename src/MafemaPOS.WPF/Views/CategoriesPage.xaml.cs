using MafemaPOS.WPF.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace MafemaPOS.WPF.Views;

public partial class CategoriesPage : Page
{
    private readonly CategoriesViewModel _viewModel;
    private readonly Action? _onBackToSales;

    public CategoriesPage(
        CategoriesViewModel viewModel,
        Action? onBackToSales = null)
    {
        InitializeComponent();

        _viewModel = viewModel;
        _onBackToSales = onBackToSales;
        DataContext = _viewModel;

        Loaded += async (_, _) =>
        {
            await _viewModel.LoadCategoriesAsync();
        };
    }

    private void BackToSales_Click(object sender, RoutedEventArgs e)
    {
        _onBackToSales?.Invoke();
    }
}