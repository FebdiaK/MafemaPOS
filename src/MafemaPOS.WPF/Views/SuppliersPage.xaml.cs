using MafemaPOS.WPF.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace MafemaPOS.WPF.Views;

public partial class SuppliersPage : Page
{
    private readonly SuppliersViewModel _viewModel;
    private readonly Action? _onBackToSales;

    public SuppliersPage(
        SuppliersViewModel viewModel,
        Action? onBackToSales = null)
    {
        InitializeComponent();

        _viewModel = viewModel;
        _onBackToSales = onBackToSales;
        DataContext = _viewModel;

        Loaded += SuppliersPage_Loaded;
    }

    private async void SuppliersPage_Loaded(
        object sender,
        RoutedEventArgs e)
    {
        await _viewModel.LoadSuppliersAsync();
    }

    private void BackToSales_Click(object sender, RoutedEventArgs e)
    {
        _onBackToSales?.Invoke();
    }
}