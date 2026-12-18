using MafemaPOS.WPF.ViewModels;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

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
    private void ReportDataGrid_PreviewMouseWheel(
    object sender,
    MouseWheelEventArgs e)
    {
        if (sender is not DataGrid dataGrid)
            return;

        var scrollViewer = FindParentScrollViewer(dataGrid);

        if (scrollViewer is null)
            return;

        e.Handled = true;

        scrollViewer.ScrollToVerticalOffset(
            scrollViewer.VerticalOffset - e.Delta);
    }

    private static ScrollViewer? FindParentScrollViewer(
        DependencyObject element)
    {
        var current = VisualTreeHelper.GetParent(element);

        while (current is not null)
        {
            if (current is ScrollViewer scrollViewer)
                return scrollViewer;

            var parent = VisualTreeHelper.GetParent(current);

            if (parent is null && current is FrameworkElement frameworkElement)
                parent = frameworkElement.Parent;

            current = parent;
        }

        return null;
    }
}