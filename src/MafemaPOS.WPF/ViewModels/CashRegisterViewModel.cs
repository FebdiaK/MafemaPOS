
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MafemaPOS.Application.CashRegister;
using System.Collections.ObjectModel;

namespace MafemaPOS.WPF.ViewModels;

public partial class CashRegisterViewModel : ObservableObject
{
    private readonly ICashRegisterService _cashRegisterService;

    public CashRegisterViewModel(ICashRegisterService cashRegisterService)
    {
        _cashRegisterService = cashRegisterService;
    }

    [ObservableProperty]
    private CashRegisterCurrentDto? currentSession;

    [ObservableProperty]
    private decimal openingCash;

    [ObservableProperty]
    private string? openingNotes;

    [ObservableProperty]
    private decimal countedCash;

    [ObservableProperty]
    private string? closingNotes;

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private string feedbackMessage = string.Empty;

    public ObservableCollection<CashRegisterHistoryDto> History { get; }
        = new();

    public bool HasOpenSession => CurrentSession is not null;

    public decimal ExpectedCash => CurrentSession?.ExpectedCash ?? 0m;

    public decimal PreviewDifference => CountedCash - ExpectedCash;

    partial void OnCurrentSessionChanged(CashRegisterCurrentDto? value)
    {
        OnPropertyChanged(nameof(HasOpenSession));
        OnPropertyChanged(nameof(ExpectedCash));
        OnPropertyChanged(nameof(PreviewDifference));
    }

    partial void OnCountedCashChanged(decimal value)
    {
        OnPropertyChanged(nameof(PreviewDifference));
    }

    public async Task LoadDataAsync()
    {
        if (IsBusy)
            return;

        try
        {
            IsBusy = true;
            FeedbackMessage = string.Empty;

            CurrentSession = await _cashRegisterService.GetCurrentAsync();

            var history = await _cashRegisterService.GetHistoryAsync();

            History.Clear();

            foreach (var session in history)
                History.Add(session);
        }
        catch (Exception ex)
        {
            FeedbackMessage = $"Error al cargar la información de caja: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task OpenCashRegisterAsync()
    {
        if (IsBusy)
            return;

        if (OpeningCash < 0)
        {
            FeedbackMessage = "El efectivo inicial no puede ser negativo.";
            return;
        }

        try
        {
            IsBusy = true;
            FeedbackMessage = string.Empty;

            var input = new CashRegisterOpenFormDto
            {
                OpeningCash = OpeningCash,
                OpeningNotes = string.IsNullOrWhiteSpace(OpeningNotes)
                    ? null
                    : OpeningNotes.Trim()
            };

            await _cashRegisterService.OpenAsync(input);

            OpeningCash = 0;
            OpeningNotes = string.Empty;

            await LoadDataAfterOperationAsync();

            FeedbackMessage = "La caja se abrió correctamente.";
        }
        catch (Exception ex)
        {
            FeedbackMessage = $"No se pudo abrir la caja: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task CloseCashRegisterAsync()
    {
        if (IsBusy)
            return;

        if (CurrentSession is null)
        {
            FeedbackMessage = "No hay una caja abierta para cerrar.";
            return;
        }

        if (CountedCash < 0)
        {
            FeedbackMessage = "El efectivo contado no puede ser negativo.";
            return;
        }

        try
        {
            IsBusy = true;
            FeedbackMessage = string.Empty;

            var input = new CashRegisterCloseFormDto
            {
                CountedCash = CountedCash,
                ClosingNotes = string.IsNullOrWhiteSpace(ClosingNotes)
                    ? null
                    : ClosingNotes.Trim()
            };

            await _cashRegisterService.CloseAsync(input);

            CountedCash = 0;
            ClosingNotes = string.Empty;

            await LoadDataAfterOperationAsync();

            FeedbackMessage = "La caja se cerró correctamente.";
        }
        catch (Exception ex)
        {
            FeedbackMessage = $"No se pudo cerrar la caja: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task RefreshAsync()
    {
        await LoadDataAsync();
    }

    private async Task LoadDataAfterOperationAsync()
    {
        // La operación ya está en curso, por eso cargamos sin volver
        // a modificar IsBusy.
        CurrentSession = await _cashRegisterService.GetCurrentAsync();

        var history = await _cashRegisterService.GetHistoryAsync();

        History.Clear();

        foreach (var session in history)
            History.Add(session);
    }
}
