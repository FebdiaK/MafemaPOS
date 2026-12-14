
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MafemaPOS.Application.Categories;
using MafemaPOS.WPF.Services;
using System.Collections.ObjectModel;
using System.Xml.Linq;

namespace MafemaPOS.WPF.ViewModels;

public partial class CategoriesViewModel : ObservableObject
{
    private readonly ICategoryService _categoryService;
    private readonly IConfirmationService _confirmationService;

    public ObservableCollection<CategoryDto> Categories { get; } = new();

    [ObservableProperty]
    private string name = string.Empty;

    [ObservableProperty]
    private int? editingCategoryId;

    [ObservableProperty]
    private string formTitle = "Nueva categoría";

    [ObservableProperty]
    private string feedbackMessage = string.Empty;

    public CategoriesViewModel(
        ICategoryService categoryService,
        IConfirmationService confirmationService)
    {
        _categoryService = categoryService;
        _confirmationService = confirmationService;
    }

    public async Task LoadCategoriesAsync()
    {
        try
        {
            var categories = await _categoryService.GetAllAsync();

            Categories.Clear();

            foreach (var category in categories)
            {
                Categories.Add(category);
            }
        }
        catch (Exception)
        {
            FeedbackMessage = "No se pudieron cargar las categorías.";
        }
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        try
        {
            var category = new CategoryFormDto
            {
                Name = Name
            };

            if (EditingCategoryId.HasValue)
            {
                await _categoryService.UpdateAsync(
                    EditingCategoryId.Value,
                    category);

                FeedbackMessage = "Categoría actualizada correctamente.";
            }
            else
            {
                await _categoryService.CreateAsync(category);

                FeedbackMessage = "Categoría creada correctamente.";
            }

            ClearForm();
            await LoadCategoriesAsync();
        }
        catch (InvalidOperationException ex)
        {
            FeedbackMessage = ex.Message;
        }
        catch (Exception)
        {
            FeedbackMessage = "Ocurrió un error al guardar la categoría.";
        }
    }

    [RelayCommand]
    private void ClearForm()
    {
        Name = string.Empty;
        EditingCategoryId = null;
        FormTitle = "Nueva categoría";
    }

    [RelayCommand]
    private void EditCategory(CategoryDto? category)
    {
        if (category is null)
            return;

        EditingCategoryId = category.Id;
        Name = category.Name;
        FormTitle = "Editar categoría";
        FeedbackMessage = string.Empty;
    }

    [RelayCommand]
    private async Task DeactivateCategoryAsync(CategoryDto? category)
    {
        if (category is null)
            return;

        bool confirmed = _confirmationService.Confirm(
            $"¿Estás seguro de que querés desactivar la categoría '{category.Name}'?",
            "Confirmar desactivación");

        if (!confirmed)
            return;

        try
        {
            await _categoryService.DeactivateAsync(category.Id);

            if (EditingCategoryId == category.Id)
            {
                ClearForm();
            }

            FeedbackMessage = "Categoría desactivada correctamente.";

            await LoadCategoriesAsync();
        }
        catch (InvalidOperationException ex)
        {
            FeedbackMessage = ex.Message;
        }
        catch (Exception)
        {
            FeedbackMessage = "Ocurrió un error al desactivar la categoría.";
        }
    }
}
