
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MafemaPOS.Application.PurchasePayments;
using MafemaPOS.Domain.Enums;
using System.Collections.ObjectModel;
using System.Globalization;

namespace MafemaPOS.WPF.ViewModels;

public partial class PurchasePaymentsViewModel : ObservableObject
{
    private readonly IPurchasePaymentService _purchasePaymentService;

    public ObservableCollection<PurchasePaymentPurchaseDto> Purchases { get; }
        = new();

    public IReadOnlyList<string> PaymentMethods { get; } =
        new[] { "Efectivo", "Transferencia" };

    [ObservableProperty]
    private PurchasePaymentPurchaseDto? selectedPurchase;

    [ObservableProperty]
    private string selectedPaymentMethod = "Efectivo";

    [ObservableProperty]
    private DateTime? paidAt = DateTime.Today;

    [ObservableProperty]
    private string amountText = string.Empty;

    [ObservableProperty]
    private string notes = string.Empty;

    [ObservableProperty]
    private decimal totalPending;

    [ObservableProperty]
    private decimal totalPaid;

    [ObservableProperty]
    private int pendingPurchasesCount;

    [ObservableProperty]
    private string feedbackMessage = string.Empty;

    public PurchasePaymentsViewModel(
        IPurchasePaymentService purchasePaymentService)
    {
        _purchasePaymentService = purchasePaymentService;
    }

    public async Task LoadDataAsync()
    {
        try
        {
            int? selectedPurchaseId = SelectedPurchase?.PurchaseId;

            var purchases = await _purchasePaymentService.GetAllAsync();

            Purchases.Clear();

            foreach (var purchase in purchases)
            {
                Purchases.Add(purchase);
            }

            TotalPending = Purchases.Sum(p => p.Balance);
            TotalPaid = Purchases.Sum(p => p.Paid);

            PendingPurchasesCount = Purchases.Count(
                p => p.Balance > 0);

            SelectedPurchase = selectedPurchaseId.HasValue
                ? Purchases.FirstOrDefault(
                    p => p.PurchaseId == selectedPurchaseId.Value)
                : null;
        }
        catch (Exception)
        {
            FeedbackMessage = "No se pudieron cargar las compras.";
        }
    }

    partial void OnSelectedPurchaseChanged(
        PurchasePaymentPurchaseDto? value)
    {
        FeedbackMessage = string.Empty;
        AmountText = string.Empty;
        Notes = string.Empty;
        PaidAt = DateTime.Today;
        SelectedPaymentMethod = "Efectivo";
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        try
        {
            if (SelectedPurchase is null)
            {
                FeedbackMessage = "Seleccioná una compra.";
                return;
            }

            if (SelectedPurchase.Balance <= 0)
            {
                FeedbackMessage = "Esta compra ya está completamente pagada.";
                return;
            }

            if (!PaidAt.HasValue)
            {
                FeedbackMessage = "Seleccioná la fecha del pago.";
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

            PaymentMethod paymentMethod = SelectedPaymentMethod switch
            {
                "Efectivo" => PaymentMethod.Cash,
                "Transferencia" => PaymentMethod.Transfer,
                _ => throw new InvalidOperationException(
                    "Seleccioná un medio de pago válido.")
            };

            var input = new PurchasePaymentFormDto
            {
                PurchaseId = SelectedPurchase.PurchaseId,
                PaidAt = PaidAt.Value,
                Amount = amount,
                PaymentMethod = paymentMethod,
                Notes = Notes
            };

            int purchaseId = SelectedPurchase.PurchaseId;

            await _purchasePaymentService.CreateAsync(input);

            await LoadDataAsync();

            SelectedPurchase = Purchases.FirstOrDefault(
                p => p.PurchaseId == purchaseId);

            FeedbackMessage = "Pago registrado correctamente.";
        }
        catch (InvalidOperationException ex)
        {
            FeedbackMessage = ex.Message;
        }
        catch (Exception)
        {
            FeedbackMessage =
                "Ocurrió un error al registrar el pago.";
        }
    }

    [RelayCommand]
    private void ClearForm()
    {
        AmountText = string.Empty;
        Notes = string.Empty;
        PaidAt = DateTime.Today;
        SelectedPaymentMethod = "Efectivo";
        FeedbackMessage = string.Empty;
    }
}
