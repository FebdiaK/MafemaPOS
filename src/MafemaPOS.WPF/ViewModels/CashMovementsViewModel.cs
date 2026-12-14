
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MafemaPOS.Application.CashMovements;
using MafemaPOS.Domain.Enums;
using System.Collections.ObjectModel;
using System.Globalization;

namespace MafemaPOS.WPF.ViewModels;

public partial class CashMovementsViewModel : ObservableObject
{
    private readonly ICashMovementService _cashMovementService;

    public ObservableCollection<CashMovementDto> Movements { get; } = new();

    public IReadOnlyList<string> MovementTypes { get; } =
        new[] { "Gasto", "Otro ingreso", "Retiro" };

    public IReadOnlyList<string> PaymentMethods { get; } =
        new[] { "Efectivo", "Transferencia" };

    [ObservableProperty]
    private string selectedMovementType = "Gasto";

    [ObservableProperty]
    private string selectedPaymentMethod = "Efectivo";

    [ObservableProperty]
    private DateTime? occurredAt = DateTime.Today;

    [ObservableProperty]
    private string category = string.Empty;

    [ObservableProperty]
    private string description = string.Empty;

    [ObservableProperty]
    private string amountText = string.Empty;

    [ObservableProperty]
    private decimal totalExpenses;

    [ObservableProperty]
    private decimal totalOtherIncome;

    [ObservableProperty]
    private decimal totalWithdrawals;

    [ObservableProperty]
    private string feedbackMessage = string.Empty;

    public CashMovementsViewModel(
        ICashMovementService cashMovementService)
    {
        _cashMovementService = cashMovementService;
    }

    public async Task LoadDataAsync()
    {
        try
        {
            var movements = await _cashMovementService.GetAllAsync();

            Movements.Clear();

            foreach (var movement in movements)
                Movements.Add(movement);

            RecalculateTotals();
        }
        catch (Exception)
        {
            FeedbackMessage =
                "No se pudieron cargar los movimientos.";
        }
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        try
        {
            if (!OccurredAt.HasValue)
            {
                FeedbackMessage = "Seleccioná la fecha del movimiento.";
                return;
            }

            if (!decimal.TryParse(
                AmountText,
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out decimal amount) || amount <= 0)
            {
                FeedbackMessage = "Ingresá un importe válido.";
                return;
            }

            if (decimal.Round(amount, 2) != amount)
            {
                FeedbackMessage =
                    "El importe admite como máximo dos decimales.";
                return;
            }

            CashMovementType type = SelectedMovementType switch
            {
                "Gasto" => CashMovementType.Expense,
                "Otro ingreso" => CashMovementType.OtherIncome,
                "Retiro" => CashMovementType.Withdrawal,
                _ => throw new InvalidOperationException(
                    "Seleccioná un tipo de movimiento válido.")
            };

            PaymentMethod paymentMethod = SelectedPaymentMethod switch
            {
                "Efectivo" => PaymentMethod.Cash,
                "Transferencia" => PaymentMethod.Transfer,
                _ => throw new InvalidOperationException(
                    "Seleccioná un medio de pago válido.")
            };

            var input = new CashMovementFormDto
            {
                Type = type,
                OccurredAt = OccurredAt.Value,
                Category = Category,
                Description = Description,
                Amount = amount,
                PaymentMethod = paymentMethod
            };

            await _cashMovementService.CreateAsync(input);

            FeedbackMessage = "Movimiento registrado correctamente.";

            ClearForm();
            await LoadDataAsync();
        }
        catch (InvalidOperationException ex)
        {
            FeedbackMessage = ex.Message;
        }
        catch (Exception)
        {
            FeedbackMessage =
                "Ocurrió un error al registrar el movimiento.";
        }
    }

    [RelayCommand]
    private void ClearForm()
    {
        SelectedMovementType = "Gasto";
        SelectedPaymentMethod = "Efectivo";
        OccurredAt = DateTime.Today;
        Category = string.Empty;
        Description = string.Empty;
        AmountText = string.Empty;
    }

    private void RecalculateTotals()
    {
        TotalExpenses = Movements
            .Where(m => m.Type == CashMovementType.Expense)
            .Sum(m => m.Amount);

        TotalOtherIncome = Movements
            .Where(m => m.Type == CashMovementType.OtherIncome)
            .Sum(m => m.Amount);

        TotalWithdrawals = Movements
            .Where(m => m.Type == CashMovementType.Withdrawal)
            .Sum(m => m.Amount);
    }
}
