using MafemaPOS.WPF.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace MafemaPOS.WPF.Views;

public partial class ReportsPage : Page
{
    private readonly ReportsViewModel _viewModel;
    private readonly Action? _onBackToSales;

    public ReportsPage(
        ReportsViewModel viewModel,
        Action? onBackToSales = null)
    {
        InitializeComponent();

        _viewModel = viewModel;
        _onBackToSales = onBackToSales;
        DataContext = _viewModel;

        Loaded += ReportsPage_Loaded;
    }

    private async void ReportsPage_Loaded(
        object sender,
        RoutedEventArgs e)
    {
        Loaded -= ReportsPage_Loaded;

        await _viewModel.LoadReportsCommand.ExecuteAsync(null);
    }

    private void BackToSales_Click(object sender, RoutedEventArgs e)
    {
        _onBackToSales?.Invoke();
    }
}