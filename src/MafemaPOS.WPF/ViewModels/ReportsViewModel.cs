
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

    [ObservableProperty]
    private bool hasInventoryReport;

    [ObservableProperty]
    private bool hasLowStockItems;

    [ObservableProperty]
    private bool hasInventoryValuationItems;

    [ObservableProperty]
    private bool hasPotentialMarginItems;

    // Estados vacíos del inventario.
    public bool HasNoLowStockItems => !HasLowStockItems;

    public bool HasNoInventoryValuationItems => !HasInventoryValuationItems;

    public bool HasNoPotentialMarginItems => !HasPotentialMarginItems;

    // Colecciones para los detalles de movimientos.
    public ObservableCollection<SupplierPaymentReportItem> SupplierPaymentItems { get; } = [];

    public ObservableCollection<ExpenseCategoryReportItem> ExpenseCategoryItems { get; } = [];

    // Colecciones para los detalles de inventario.
    public ObservableCollection<LowStockInventoryItem> LowStockItems { get; } = [];

    public ObservableCollection<InventoryValuationReportItem> InventoryValuationItems { get; } = [];

    public ObservableCollection<ProductMarginReportItem> PotentialMarginItems { get; } = [];

    // Balance de movimientos.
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

    // =========================================================
    // CARGA GENERAL DE REPORTES
    // =========================================================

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

            // El inventario representa el estado actual.
            // No depende del período seleccionado.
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

    // =========================================================
    // FILTROS DE FECHA
    // =========================================================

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

    // =========================================================
    // MOVIMIENTOS
    // =========================================================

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
                ? (double)(
                    item.TotalAmount
                    / MovementsReport.TotalExpenses
                    * 100m)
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
                ? (double)(
                    item.TotalAmount
                    / MovementsReport.SupplierPayments
                    * 100m)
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

    // =========================================================
    // INVENTARIO
    // =========================================================

    partial void OnInventoryReportChanged(InventoryReportDto? value)
    {
        RefreshInventoryDetails();
    }

    partial void OnHasLowStockItemsChanged(bool value)
    {
        OnPropertyChanged(nameof(HasNoLowStockItems));
    }

    partial void OnHasInventoryValuationItemsChanged(bool value)
    {
        OnPropertyChanged(nameof(HasNoInventoryValuationItems));
    }

    partial void OnHasPotentialMarginItemsChanged(bool value)
    {
        OnPropertyChanged(nameof(HasNoPotentialMarginItems));
    }

    private void RefreshInventoryDetails()
    {
        LowStockItems.Clear();
        InventoryValuationItems.Clear();
        PotentialMarginItems.Clear();

        HasInventoryReport = InventoryReport is not null;

        HasLowStockItems = false;
        HasInventoryValuationItems = false;
        HasPotentialMarginItems = false;

        if (InventoryReport is null)
            return;

        // -----------------------------------------------------
        // PRODUCTOS CON BAJO STOCK
        // Ordenados por mayor cantidad faltante.
        // -----------------------------------------------------

        var lowStockProducts = InventoryReport.LowStockProducts
            .Select(item => new LowStockInventoryItem
            {
                ProductId = item.ProductId,
                ProductName = item.ProductName,
                CategoryName = item.CategoryName,
                Stock = item.Stock,
                MinimumStock = item.MinimumStock,
                MissingQuantity = Math.Max(
                    0m,
                    item.MinimumStock - item.Stock)
            })
            .OrderByDescending(item => item.MissingQuantity)
            .ThenBy(item => item.ProductName)
            .ToList();

        foreach (var item in lowStockProducts)
        {
            LowStockItems.Add(item);
        }

        HasLowStockItems = LowStockItems.Count > 0;

        // -----------------------------------------------------
        // VALUACIÓN FIFO
        // Ordenada por mayor capital invertido.
        // -----------------------------------------------------

        var valuationProducts = InventoryReport.InventoryValuation
            .Select(item => new InventoryValuationReportItem
            {
                ProductId = item.ProductId,
                ProductName = item.ProductName,
                StockQuantity = item.StockQuantity,
                InventoryValue = item.InventoryValue,

                ParticipationPercentage = InventoryReport.TotalInventoryValue > 0
                    ? (double)(
                        item.InventoryValue
                        / InventoryReport.TotalInventoryValue
                        * 100m)
                    : 0
            })
            .OrderByDescending(item => item.InventoryValue)
            .ThenBy(item => item.ProductName)
            .ToList();

        foreach (var item in valuationProducts)
        {
            InventoryValuationItems.Add(item);
        }

        HasInventoryValuationItems = InventoryValuationItems.Count > 0;

        // -----------------------------------------------------
        // RENTABILIDAD POTENCIAL
        // Ordenada por mayor ganancia estimada por unidad.
        // -----------------------------------------------------

        var marginProducts = InventoryReport.BestMarginProducts
            .Select(item => new ProductMarginReportItem
            {
                ProductId = item.ProductId,
                ProductName = item.ProductName,
                CostPrice = item.CostPrice,
                SalePrice = item.SalePrice,
                GrossMargin = item.GrossMargin,
                GrossMarginPercentage = item.GrossMarginPercentage
            })
            .OrderByDescending(item => item.GrossMargin)
            .ThenBy(item => item.ProductName)
            .ToList();

        foreach (var item in marginProducts)
        {
            PotentialMarginItems.Add(item);
        }

        HasPotentialMarginItems = PotentialMarginItems.Count > 0;
    }
}

// =============================================================
// ELEMENTOS DE DETALLE DE MOVIMIENTOS
// =============================================================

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

// =============================================================
// ELEMENTOS DE DETALLE DE INVENTARIO
// =============================================================

public class LowStockInventoryItem
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public string? CategoryName { get; set; }

    public decimal Stock { get; set; }

    public decimal MinimumStock { get; set; }

    public decimal MissingQuantity { get; set; }
}

public class InventoryValuationReportItem
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public decimal StockQuantity { get; set; }

    public decimal InventoryValue { get; set; }

    public double ParticipationPercentage { get; set; }
}

public class ProductMarginReportItem
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public decimal CostPrice { get; set; }

    public decimal SalePrice { get; set; }

    public decimal GrossMargin { get; set; }

    public decimal GrossMarginPercentage { get; set; }
}
