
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

    public SalesHistoryViewModel(ISaleService saleService)
    {
        _saleService = saleService;
    }

    [RelayCommand]
    private async Task LoadSalesAsync()
    {
        try
        {
            IsBusy = true;
            FeedbackMessage = string.Empty;

            var sales = await _saleService.GetAllAsync();

            Sales.Clear();

            foreach (var sale in sales)
            {
                Sales.Add(sale);
            }

            // Seleccionar automáticamente la venta más reciente.
            SelectedSale = Sales.FirstOrDefault();

            if (Sales.Count == 0)
            {
                FeedbackMessage = "Todavía no hay ventas registradas.";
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
}
