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
    public ObservableCollection<SupplierPaymentReportItem> SupplierPaymentItems { get; } = [];
    public ObservableCollection<ExpenseCategoryReportItem> ExpenseCategoryItems { get; } = [];

    public decimal MovementBalance =>
        MovementsReport is null
            ? 0m
            : MovementsReport.OtherIncome
                - MovementsReport.TotalExpenses
                - MovementsReport.Withdrawals;

    public string MovementBalanceStatus =>
        MovementBalance >= 0
            ? "Balance positivo"
            : "Balance negativo";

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
            ErrorMessage = "La fecha inicial no puede ser posterior a la fecha final.";
            return;
        }

        try
        {
            IsBusy = true;
            ErrorMessage = null;

            var fromDateValue = FromDate.Value.Date;
            var toDateValue = ToDate.Value.Date;

            var financialTask = _reportService.GetFinancialSummaryAsync(
                fromDateValue, toDateValue);

            var salesTask = _reportService.GetSalesReportAsync(
                fromDateValue, toDateValue);

            var movementsTask = _reportService.GetMovementsReportAsync(
                fromDateValue, toDateValue);

            var inventoryTask = _reportService.GetInventoryReportAsync();

            await Task.WhenAll(
                financialTask,
                salesTask,
                movementsTask,
                inventoryTask);

            FinancialSummary = await financialTask;
            SalesReport = await salesTask;
            MovementsReport = await movementsTask;
            InventoryReport = await inventoryTask;
        }
        catch (Exception ex)
        {
            ErrorMessage = $"No se pudieron cargar los reportes: {ex.Message}";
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

    partial void OnMovementsReportChanged(MovementsReportDto? value)
    {
        OnPropertyChanged(nameof(MovementBalance));
        OnPropertyChanged(nameof(MovementBalanceStatus));

        RefreshMovementDetails();
    }

    private void RefreshMovementDetails()
    {
        ExpenseCategoryItems.Clear();
        SupplierPaymentItems.Clear();

        if (MovementsReport is null)
            return;

        // Gastos por categoría: mayor importe primero.
        var expenses = MovementsReport.ExpensesByCategory
            .OrderByDescending(item => item.TotalAmount)
            .ToList();

        foreach (var item in expenses)
        {
            var percentage = MovementsReport.TotalExpenses > 0
                ? (double)(item.TotalAmount / MovementsReport.TotalExpenses * 100m)
                : 0;

            ExpenseCategoryItems.Add(new ExpenseCategoryReportItem
            {
                Category = item.Category,
                MovementCount = item.MovementCount,
                TotalAmount = item.TotalAmount,
                Percentage = percentage
            });
        }

        // Pagos a proveedores: mayor importe primero.
        var supplierPayments = MovementsReport.SupplierPaymentsByMethod
            .OrderByDescending(item => item.TotalAmount)
            .ToList();

        foreach (var item in supplierPayments)
        {
            var percentage = MovementsReport.SupplierPayments > 0
                ? (double)(item.TotalAmount / MovementsReport.SupplierPayments * 100m)
                : 0;

            SupplierPaymentItems.Add(new SupplierPaymentReportItem
            {
                Method = item.Method.ToString(),
                PaymentCount = item.PaymentCount,
                TotalAmount = item.TotalAmount,
                Percentage = percentage
            });
        }
    }
}

public class SupplierPaymentReportItem
{
    public string Method { get; set; } = string.Empty;
    public int PaymentCount { get; set; }
    public decimal TotalAmount { get; set; }
    public double Percentage { get; set; }
}
public class ExpenseCategoryReportItem
{
    public string Category { get; set; } = string.Empty;
    public int MovementCount { get; set; }
    public decimal TotalAmount { get; set; }
    public double Percentage { get; set; }
}