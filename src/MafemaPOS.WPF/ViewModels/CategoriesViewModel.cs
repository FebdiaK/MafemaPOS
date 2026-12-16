using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MafemaPOS.Application.Categories;
using MafemaPOS.WPF.Services;
using System.Collections.ObjectModel;

namespace MafemaPOS.WPF.ViewModels;

public partial class CategoriesViewModel : ObservableObject
{
    private readonly ICategoryService _categoryService;
    private readonly IConfirmationService _confirmationService;
    public event Action? CategoriesChanged;

    private List<CategoryDto> _allCategories = new();

    public ObservableCollection<CategoryDto> Categories { get; } = new();

    public ObservableCollection<CategoryParentOptionViewModel> AvailableParentCategories { get; } = new();

    [ObservableProperty]
    private string name = string.Empty;

    [ObservableProperty]
    private int? editingCategoryId;

    [ObservableProperty]
    private int? selectedParentCategoryId;

    [ObservableProperty]
    private string formTitle = "Nueva categoría";

    [ObservableProperty]
    private string feedbackMessage = string.Empty;

    [ObservableProperty]
    private bool isFormOpen;

    [ObservableProperty]
    private bool isParentSelectionEnabled;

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
            _allCategories = (await _categoryService.GetAllAsync()).ToList();

            Categories.Clear();

            foreach (var category in _allCategories.OrderBy(c => c.Name))
            {
                Categories.Add(category);
            }

            if (EditingCategoryId.HasValue)
            {
                LoadAvailableParentCategories(EditingCategoryId.Value);
            }
        }
        catch (Exception ex)
        {
            FeedbackMessage = $"Error al cargar categorías: {ex.Message}";
            System.Diagnostics.Debug.WriteLine(ex.ToString());
        }
    }


    [RelayCommand]
    private void PrepareCreateRoot()
    {
        ClearForm();

        FormTitle = "Nueva categoría";

        LoadAvailableParentCategories();

        // Ahora se puede elegir una categoría superior.
        IsParentSelectionEnabled = true;

        IsFormOpen = true;
    }



    [RelayCommand]
    private void PrepareCreateChild(CategoryDto? parent)
    {
        if (parent is null)
            return;

        ClearForm();

        FormTitle = $"Nueva subcategoría de {parent.Name}";

        // Primero cargamos las categorías disponibles.
        LoadAvailableParentCategories();

        // Después seleccionamos la categoría que será el padre.
        SelectedParentCategoryId = parent.Id;

        // En una creación desde el árbol, el padre queda fijo.
        IsParentSelectionEnabled = false;

        IsFormOpen = true;
    }

    [RelayCommand]
    private void EditCategory(CategoryDto? category)
    {
        if (category is null)
            return;

        EditingCategoryId = category.Id;
        Name = category.Name;
        SelectedParentCategoryId = category.ParentCategoryId;

        FormTitle = "Editar categoría";
        FeedbackMessage = string.Empty;

        IsParentSelectionEnabled = true;

        LoadAvailableParentCategories(category.Id);

        IsFormOpen = true;
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        try
        {
            var category = new CategoryFormDto
            {
                Name = Name,
                ParentCategoryId = SelectedParentCategoryId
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
            CategoriesChanged?.Invoke();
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
        SelectedParentCategoryId = null;
        FormTitle = "Nueva categoría";
        IsParentSelectionEnabled = false;
        IsFormOpen = false;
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
            CategoriesChanged?.Invoke();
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


    private void LoadAvailableParentCategories(int? categoryBeingEdited = null)
    {
        AvailableParentCategories.Clear();

        // Opción para crear una categoría raíz.
        AvailableParentCategories.Add(new CategoryParentOptionViewModel
        {
            Id = null,
            DisplayPath = "Categoría raíz (sin padre)"
        });

        HashSet<int> excludedIds = new();

        // Al editar, excluimos la categoría actual y todos sus descendientes.
        if (categoryBeingEdited.HasValue)
        {
            excludedIds.Add(categoryBeingEdited.Value);

            var pendingIds = new Stack<int>();
            pendingIds.Push(categoryBeingEdited.Value);

            while (pendingIds.Count > 0)
            {
                int currentId = pendingIds.Pop();

                var children = _allCategories
                    .Where(c => c.ParentCategoryId == currentId);

                foreach (var child in children)
                {
                    if (excludedIds.Add(child.Id))
                        pendingIds.Push(child.Id);
                }
            }
        }

        foreach (var category in _allCategories
            .Where(c => !excludedIds.Contains(c.Id))
            .OrderBy(c => c.Name))
        {
            AvailableParentCategories.Add(
                new CategoryParentOptionViewModel
                {
                    Id = category.Id,
                    DisplayPath = GetCategoryPath(category)
                });
        }
    }

    private string GetCategoryPath(CategoryDto category)
    {
        var path = new List<string>();
        var currentCategory = category;

        while (currentCategory is not null)
        {
            path.Insert(0, currentCategory.Name);

            if (!currentCategory.ParentCategoryId.HasValue)
                break;

            currentCategory = _allCategories.FirstOrDefault(
                c => c.Id == currentCategory.ParentCategoryId.Value);

            if (currentCategory is null)
                break;
        }

        return string.Join(" / ", path);
    }

}