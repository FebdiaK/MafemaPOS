
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MafemaPOS.Application.Suppliers;
using MafemaPOS.WPF.Services;
using System.Collections.ObjectModel;

namespace MafemaPOS.WPF.ViewModels;

public partial class SuppliersViewModel : ObservableObject
{
    private readonly ISupplierService _supplierService;
    private readonly IConfirmationService _confirmationService;

    public ObservableCollection<SupplierDto> Suppliers { get; } = new();

    [ObservableProperty]
    private string name = string.Empty;

    [ObservableProperty]
    private string phone = string.Empty;

    [ObservableProperty]
    private string notes = string.Empty;

    [ObservableProperty]
    private int? editingSupplierId;

    [ObservableProperty]
    private string formTitle = "Nuevo proveedor";

    [ObservableProperty]
    private string feedbackMessage = string.Empty;

    public SuppliersViewModel(
        ISupplierService supplierService,
        IConfirmationService confirmationService)
    {
        _supplierService = supplierService;
        _confirmationService = confirmationService;
    }

    public async Task LoadSuppliersAsync()
    {
        try
        {
            var suppliers = await _supplierService.GetAllAsync();

            Suppliers.Clear();

            foreach (var supplier in suppliers)
            {
                Suppliers.Add(supplier);
            }
        }
        catch (Exception)
        {
            FeedbackMessage = "No se pudieron cargar los proveedores.";
        }
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        try
        {
            var supplier = new SupplierFormDto
            {
                Name = Name,
                Phone = Phone,
                Notes = Notes
            };

            if (EditingSupplierId.HasValue)
            {
                await _supplierService.UpdateAsync(
                    EditingSupplierId.Value,
                    supplier);

                FeedbackMessage = "Proveedor actualizado correctamente.";
            }
            else
            {
                await _supplierService.CreateAsync(supplier);

                FeedbackMessage = "Proveedor registrado correctamente.";
            }

            ClearForm();
            await LoadSuppliersAsync();
        }
        catch (InvalidOperationException ex)
        {
            FeedbackMessage = ex.Message;
        }
        catch (Exception)
        {
            FeedbackMessage = "Ocurrió un error al guardar el proveedor.";
        }
    }

    [RelayCommand]
    private void ClearForm()
    {
        Name = string.Empty;
        Phone = string.Empty;
        Notes = string.Empty;

        EditingSupplierId = null;
        FormTitle = "Nuevo proveedor";
    }

    [RelayCommand]
    private void EditSupplier(SupplierDto? supplier)
    {
        if (supplier is null)
            return;

        EditingSupplierId = supplier.Id;
        Name = supplier.Name;
        Phone = supplier.Phone ?? string.Empty;
        Notes = supplier.Notes ?? string.Empty;

        FormTitle = "Editar proveedor";
        FeedbackMessage = string.Empty;
    }

    [RelayCommand]
    private async Task DeactivateSupplierAsync(SupplierDto? supplier)
    {
        if (supplier is null)
            return;

        bool confirmed = _confirmationService.Confirm(
            $"¿Estás seguro de que querés desactivar al proveedor '{supplier.Name}'?",
            "Confirmar desactivación");

        if (!confirmed)
            return;

        try
        {
            await _supplierService.DeactivateAsync(supplier.Id);

            if (EditingSupplierId == supplier.Id)
            {
                ClearForm();
            }

            FeedbackMessage = "Proveedor desactivado correctamente.";

            await LoadSuppliersAsync();
        }
        catch (InvalidOperationException ex)
        {
            FeedbackMessage = ex.Message;
        }
        catch (Exception)
        {
            FeedbackMessage = "Ocurrió un error al desactivar el proveedor.";
        }
    }
}
