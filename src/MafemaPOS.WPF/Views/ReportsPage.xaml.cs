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

        var gridScrollViewer = FindVisualChild<ScrollViewer>(dataGrid);

        if (gridScrollViewer is null)
            return;

        // Primero intentamos desplazar la tabla.
        bool canScrollGrid = e.Delta > 0
            ? gridScrollViewer.VerticalOffset > 0
            : gridScrollViewer.VerticalOffset < gridScrollViewer.ScrollableHeight;

        if (canScrollGrid)
        {
            gridScrollViewer.ScrollToVerticalOffset(
                gridScrollViewer.VerticalOffset - e.Delta);

            e.Handled = true;
            return;
        }

        // Si la tabla llegó a su límite, desplazamos la página.
        var parentScrollViewer = FindParentScrollViewer(dataGrid);

        if (parentScrollViewer is not null)
        {
            parentScrollViewer.ScrollToVerticalOffset(
                parentScrollViewer.VerticalOffset - e.Delta);
        }

        e.Handled = true;
    }

    private static T? FindVisualChild<T>(DependencyObject parent)
        where T : DependencyObject
    {
        for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);

            if (child is T result)
                return result;

            var descendant = FindVisualChild<T>(child);

            if (descendant is not null)
                return descendant;
        }

        return null;
    }

    private static ScrollViewer? FindParentScrollViewer(
        DependencyObject element)
    {
        DependencyObject? current = element;

        while (current is not null)
        {
            current = GetParent(current);

            if (current is ScrollViewer scrollViewer)
                return scrollViewer;
        }

        return null;
    }

    private static DependencyObject? GetParent(DependencyObject element)
    {
        if (element is Visual || element is System.Windows.Media.Media3D.Visual3D)
        {
            var parent = VisualTreeHelper.GetParent(element);

            if (parent is not null)
                return parent;
        }

        return LogicalTreeHelper.GetParent(element);
    }
}