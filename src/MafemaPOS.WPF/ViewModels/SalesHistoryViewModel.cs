
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MafemaPOS.Application.Sales;
using System.Collections.ObjectModel;

namespace MafemaPOS.WPF.ViewModels;

public partial class SalesHistoryViewModel : ObservableObject
{
    private readonly ISaleService _saleService;

    public ObservableCollection<SaleDto> Sales { get; } = new();

    [ObservableProperty]
    private SaleDto? selectedSale;

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private string feedbackMessage = string.Empty;

    [ObservableProperty]
    private DateTime? fromDate = DateTime.Today;

    [ObservableProperty]
    private DateTime? toDate = DateTime.Today;
    [ObservableProperty]
    private decimal totalSalesAmount;

    [ObservableProperty]
    private decimal totalGrossProfit;

    [ObservableProperty]
    private int completedSalesCount;

    public SalesHistoryViewModel(ISaleService saleService)
    {
        _saleService = saleService;
    }

    [RelayCommand]
    private async Task LoadSalesAsync()
    {
        if (!FromDate.HasValue || !ToDate.HasValue)
        {
            FeedbackMessage = "Seleccioná ambas fechas para filtrar.";
            return;
        }

        if (FromDate.Value.Date > ToDate.Value.Date)
        {
            FeedbackMessage =
                "La fecha inicial no puede ser posterior a la fecha final.";
            return;
        }

        try
        {
            IsBusy = true;
            FeedbackMessage = string.Empty;

            var sales = await _saleService.GetByDateRangeAsync(
                FromDate.Value,
                ToDate.Value);

            Sales.Clear();

            foreach (var sale in sales)
            {
                Sales.Add(sale);
            }

            var completedSales = Sales
                .Where(s => s.Status == MafemaPOS.Domain.Enums.SaleStatus.Completed)
                .ToList();

            TotalSalesAmount = completedSales.Sum(s => s.Total);
            TotalGrossProfit = completedSales.Sum(s => s.GrossProfit);
            CompletedSalesCount = completedSales.Count;

            SelectedSale = Sales.FirstOrDefault();

            if (Sales.Count == 0)
            {
                FeedbackMessage =
                    "No hay ventas registradas en el período seleccionado.";
            }
        }
        catch (Exception ex)
        {
            FeedbackMessage =
                $"Error al cargar el historial: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task ShowTodayAsync()
    {
        await ApplyQuickRangeAsync(
            DateTime.Today,
            DateTime.Today);
    }

    [RelayCommand]
    private async Task ShowYesterdayAsync()
    {
        var yesterday = DateTime.Today.AddDays(-1);

        await ApplyQuickRangeAsync(
            yesterday,
            yesterday);
    }

    [RelayCommand]
    private async Task ShowLast7DaysAsync()
    {
        await ApplyQuickRangeAsync(
            DateTime.Today.AddDays(-6),
            DateTime.Today);
    }

    [RelayCommand]
    private async Task ShowLast30DaysAsync()
    {
        await ApplyQuickRangeAsync(
            DateTime.Today.AddDays(-29),
            DateTime.Today);
    }

    [RelayCommand]
    private async Task ShowCurrentMonthAsync()
    {
        var today = DateTime.Today;
        var firstDayOfMonth = new DateTime(
            today.Year,
            today.Month,
            1);

        await ApplyQuickRangeAsync(
            firstDayOfMonth,
            today);
    }

    private async Task ApplyQuickRangeAsync(
        DateTime start,
        DateTime end)
    {
        FromDate = start;
        ToDate = end;

        await LoadSalesAsync();
    }
}
