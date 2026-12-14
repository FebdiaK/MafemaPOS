
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MafemaPOS.Application.Reports.DTOs;
using MafemaPOS.Application.Reports.Interfaces;
using System.Collections.ObjectModel;
namespace MafemaPOS.WPF.ViewModels;

public partial class ReportsViewModel : ObservableObject
{
    private readonly IReportService _reportService;

    [ObservableProperty]
    private DateTime? fromDate = DateTime.Today;

    [ObservableProperty]
    private DateTime? toDate = DateTime.Today;

    [ObservableProperty]
    private FinancialSummaryDto? financialSummary;

    [ObservableProperty]
    private SalesReportDto? salesReport;

    [ObservableProperty]
    private MovementsReportDto? movementsReport;

    [ObservableProperty]
    private InventoryReportDto? inventoryReport;

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private string? errorMessage;

    public ObservableCollection<ReportBarItem> SalesChartItems { get; }
        = [];

    public ObservableCollection<ReportBarItem> ExpenseChartItems { get; }
        = [];

    public ReportsViewModel(IReportService reportService)
    {
        _reportService = reportService;
    }

    [RelayCommand]
    private async Task LoadReportsAsync()
    {
        if (IsBusy)
            return;

        if (FromDate is null || ToDate is null)
        {
            ErrorMessage = "Seleccioná ambas fechas.";
            return;
        }

        if (FromDate.Value.Date > ToDate.Value.Date)
        {
            ErrorMessage =
                "La fecha inicial no puede ser posterior a la fecha final.";
            return;
        }

        try
        {
            IsBusy = true;
            ErrorMessage = null;

            var fromDateValue = FromDate.Value.Date;
            var toDateValue = ToDate.Value.Date;

            var financialTask =
                _reportService.GetFinancialSummaryAsync(fromDateValue, toDateValue);

            var salesTask =
                _reportService.GetSalesReportAsync(fromDateValue, toDateValue);

            var movementsTask =
                _reportService.GetMovementsReportAsync(fromDateValue, toDateValue);

            var inventoryTask =
                _reportService.GetInventoryReportAsync();

            await Task.WhenAll(
                financialTask,
                salesTask,
                movementsTask,
                inventoryTask);

            FinancialSummary = await financialTask;
            SalesReport = await salesTask;
            MovementsReport = await movementsTask;
            InventoryReport = await inventoryTask;

            RefreshCharts();
        }
        catch (Exception ex)
        {
            ErrorMessage =
                $"No se pudieron cargar los reportes: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private void SetToday()
    {
        FromDate = DateTime.Today;
        ToDate = DateTime.Today;
        LoadReportsCommand.Execute(null);
    }

    [RelayCommand]
    private void SetLastSevenDays()
    {
        FromDate = DateTime.Today.AddDays(-6);
        ToDate = DateTime.Today;
        LoadReportsCommand.Execute(null);
    }

    [RelayCommand]
    private void SetCurrentMonth()
    {
        var today = DateTime.Today;

        FromDate = new DateTime(today.Year, today.Month, 1);
        ToDate = today;

        LoadReportsCommand.Execute(null);
    }

    private void RefreshCharts()
    {
        SalesChartItems.Clear();
        ExpenseChartItems.Clear();

        if (SalesReport is not null)
        {
            var maxSales = SalesReport.SalesByDay
                .Select(item => item.TotalSales)
                .DefaultIfEmpty(0m)
                .Max();

            foreach (var item in SalesReport.SalesByDay)
            {
                SalesChartItems.Add(new ReportBarItem
                {
                    Label = item.Date.ToString("dd/MM"),
                    Value = item.TotalSales,
                    Percentage = maxSales > 0
                        ? (double)(item.TotalSales / maxSales * 100m)
                        : 0
                });
            }
        }

        if (MovementsReport is not null)
        {
            var maxExpense = MovementsReport.ExpensesByCategory
                .Select(item => item.TotalAmount)
                .DefaultIfEmpty(0m)
                .Max();

            foreach (var item in MovementsReport.ExpensesByCategory)
            {
                ExpenseChartItems.Add(new ReportBarItem
                {
                    Label = item.Category,
                    Value = item.TotalAmount,
                    Percentage = maxExpense > 0
                        ? (double)(item.TotalAmount / maxExpense * 100m)
                        : 0
                });
            }
        }
    }
}

public class ReportBarItem
{
    public string Label { get; set; } = string.Empty;

    public decimal Value { get; set; }

    public double Percentage { get; set; }
}
