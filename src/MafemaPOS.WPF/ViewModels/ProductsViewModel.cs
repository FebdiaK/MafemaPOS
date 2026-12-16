
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MafemaPOS.Application.Categories;
using MafemaPOS.Application.Products;
using MafemaPOS.WPF.Services;
using System.Collections.ObjectModel;
using System.Globalization;

namespace MafemaPOS.WPF.ViewModels;

public partial class ProductsViewModel : ObservableObject
{
    private readonly IProductService _productService;
    private readonly IConfirmationService _confirmationService;
    private readonly ICategoryService _categoryService;

    private List<ProductDto> _loadedProducts = new();
    private List<CategoryDto> _loadedCategories = new();

    public ObservableCollection<CategoryDto> Categories { get; } = new();
    public ObservableCollection<ProductCategoryOptionViewModel> CategoryOptions { get; } = new();

    private List<CategoryDto> _categoryPathCategories = new();

    public ObservableCollection<ProductDto> Products { get; } = new();

    public ObservableCollection<CategoryTreeItemViewModel> CategoryTree { get; } = new();

    [ObservableProperty]
    private string searchText = string.Empty;

    [ObservableProperty]
    private string name = string.Empty;

    [ObservableProperty]
    private string barcode = string.Empty;

    [ObservableProperty]
    private string costPriceText = "0";

    [ObservableProperty]
    private string salePriceText = "0";

    [ObservableProperty]
    private string stockText = "0";

    [ObservableProperty]
    private string minimumStockText = "0";

    [ObservableProperty]
    private int? editingProductId;

    [ObservableProperty]
    private string formTitle = "Nuevo producto";

    [ObservableProperty]
    private string feedbackMessage = string.Empty;

    [ObservableProperty]
    private int? selectedCategoryId;

    [ObservableProperty]
    private int? selectedTreeCategoryId;

    [ObservableProperty]
    private bool isEditing;

    [ObservableProperty]
    private bool isFormOpen;

    public bool IsCreating => !IsEditing;

    partial void OnIsEditingChanged(bool value)
    {
        OnPropertyChanged(nameof(IsCreating));
    }

    partial void OnSelectedTreeCategoryIdChanged(int? value)
    {
        ApplyProductFilters();
    }

    public ProductsViewModel(
        IProductService productService,
        IConfirmationService confirmationService,
        ICategoryService categoryService)
    {
        _productService = productService;
        _confirmationService = confirmationService;
        _categoryService = categoryService;
    }

    [RelayCommand]
    private void OpenNewProduct()
    {
        ClearForm();
        IsFormOpen = true;
    }

    [RelayCommand]
    private void CloseForm()
    {
        IsFormOpen = false;
        ClearForm();
    }

    public async Task LoadProductsAsync()
    {
        try
        {
            await LoadCategoriesAsync();

            _loadedProducts = (await _productService.GetAllAsync(SearchText))
                .ToList();

            ApplyProductFilters();
        }
        catch (Exception ex)
        {
            FeedbackMessage = $"Error al cargar productos: {ex.Message}";
            System.Diagnostics.Debug.WriteLine(ex.ToString());
        }
    }

    private async Task LoadCategoriesAsync(int? selectedCategoryId = null)
    {
        _loadedCategories = (await _categoryService.GetAllAsync())
            .ToList();

        _categoryPathCategories = _loadedCategories.ToList();

        Categories.Clear();

        foreach (var category in _loadedCategories)
        {
            Categories.Add(category);
        }

        // Conservamos temporalmente la categoría inactiva
        // si pertenece al producto que estamos editando.
        if (selectedCategoryId.HasValue && !Categories.Any(c => c.Id == selectedCategoryId.Value))
        {
            var allCategories = await _categoryService.GetAllAsync(
                includeInactive: true);

            _categoryPathCategories = allCategories.ToList();

            var historicalCategory = allCategories.FirstOrDefault(
                c => c.Id == selectedCategoryId.Value);

            if (historicalCategory is not null)
            {
                Categories.Add(historicalCategory);
            }
        }

        BuildCategoryTree();
        BuildCategoryOptions();
    }

    private void BuildCategoryTree()
    {
        CategoryTree.Clear();

        var allProductsNode = new CategoryTreeItemViewModel
        {
            Id = 0,
            Name = "Todos los productos"
        };

        CategoryTree.Add(allProductsNode);

        // Agrupamos únicamente las categorías que tienen padre.
        // Las categorías raíz tienen ParentCategoryId = null.
        var categoriesByParent = _loadedCategories
            .Where(c => c.ParentCategoryId.HasValue)
            .GroupBy(c => c.ParentCategoryId!.Value)
            .ToDictionary(
                group => group.Key,
                group => group.OrderBy(c => c.Name).ToList());

        // Las categorías raíz se agregan directamente debajo
        // de "Todos los productos".
        var rootCategories = _loadedCategories
            .Where(c => c.ParentCategoryId is null)
            .OrderBy(c => c.Name);

        void AddChildren(
            ObservableCollection<CategoryTreeItemViewModel> target,
            int parentId)
        {
            if (!categoriesByParent.TryGetValue(parentId, out var children))
            {
                return;
            }

            foreach (var category in children)
            {
                var node = new CategoryTreeItemViewModel
                {
                    Id = category.Id,
                    Name = category.Name
                };

                target.Add(node);

                AddChildren(node.Children, category.Id);
            }
        }

        foreach (var category in rootCategories)
        {
            var node = new CategoryTreeItemViewModel
            {
                Id = category.Id,
                Name = category.Name
            };

            allProductsNode.Children.Add(node);

            AddChildren(node.Children, category.Id);
        }
    }


    private void BuildCategoryOptions()
    {
        CategoryOptions.Clear();

        foreach (var category in Categories.OrderBy(c => c.Name))
        {
            CategoryOptions.Add(new ProductCategoryOptionViewModel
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
        var visitedIds = new HashSet<int>();

        while (currentCategory is not null)
        {
            if (!visitedIds.Add(currentCategory.Id))
                break;

            path.Insert(0, currentCategory.Name);

            if (!currentCategory.ParentCategoryId.HasValue)
                break;

            currentCategory = _categoryPathCategories.FirstOrDefault(
                c => c.Id == currentCategory.ParentCategoryId.Value);
        }

        return string.Join(" / ", path);
    }


    private void ApplyProductFilters()
    {
        IEnumerable<ProductDto> filteredProducts = _loadedProducts;

        if (SelectedTreeCategoryId.HasValue)
        {
            var categoryIds = GetDescendantCategoryIds(
                SelectedTreeCategoryId.Value);

            filteredProducts = filteredProducts.Where(
                p => p.CategoryId.HasValue &&
                     categoryIds.Contains(p.CategoryId.Value));
        }

        Products.Clear();

        foreach (var product in filteredProducts)
        {
            Products.Add(product);
        }
    }

    private HashSet<int> GetDescendantCategoryIds(int categoryId)
    {
        var result = new HashSet<int> { categoryId };

        var pendingIds = new Stack<int>();
        pendingIds.Push(categoryId);

        while (pendingIds.Count > 0)
        {
            var currentId = pendingIds.Pop();

            foreach (var child in _loadedCategories.Where(
                c => c.ParentCategoryId == currentId))
            {
                if (result.Add(child.Id))
                {
                    pendingIds.Push(child.Id);
                }
            }
        }

        return result;
    }

    [RelayCommand]
    private void ShowAllProducts()
    {
        SelectedTreeCategoryId = null;
    }

    [RelayCommand]
    private async Task SearchAsync()
    {
        await LoadProductsAsync();
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (!TryGetFormData(out var formData))
        {
            return;
        }

        try
        {
            string successMessage;

            if (EditingProductId.HasValue)
            {
                await _productService.UpdateAsync(
                    EditingProductId.Value,
                    formData);

                successMessage = "Producto actualizado correctamente.";
            }
            else
            {
                await _productService.CreateAsync(formData);

                successMessage = "Producto creado correctamente.";
            }

            ClearForm();

            await LoadProductsAsync();

            IsFormOpen = false;
            FeedbackMessage = successMessage;
        }
        catch (InvalidOperationException ex)
        {
            FeedbackMessage = ex.Message;
        }
        catch (Exception)
        {
            FeedbackMessage = "Ocurrió un error al guardar el producto.";
        }
    }

    [RelayCommand]
    private void ClearForm()
    {
        EditingProductId = null;
        IsEditing = false;

        FormTitle = "Nuevo producto";

        Name = string.Empty;
        Barcode = string.Empty;

        CostPriceText = "0";
        SalePriceText = "0";
        StockText = "0";
        MinimumStockText = "0";

        FeedbackMessage = string.Empty;
        SelectedCategoryId = null;

        var inactiveCategories = Categories
            .Where(c => !c.IsActive)
            .ToList();

        foreach (var category in inactiveCategories)
        {
            Categories.Remove(category);
        }
    }

    [RelayCommand]
    private async Task EditProductAsync(ProductDto? product)
    {
        if (product is null)
        {
            return;
        }

        await LoadCategoriesAsync(product.CategoryId);

        EditingProductId = product.Id;
        IsEditing = true;

        Name = product.Name;
        Barcode = product.Barcode ?? string.Empty;

        CostPriceText = FormatDecimal(product.CostPrice);
        SalePriceText = FormatDecimal(product.SalePrice);
        StockText = FormatDecimal(product.Stock);
        MinimumStockText = FormatDecimal(product.MinimumStock);

        SelectedCategoryId = product.CategoryId;

        FormTitle = "Editar producto";
        FeedbackMessage = string.Empty;
        IsFormOpen = true;
    }

    [RelayCommand]
    private async Task DeactivateProduct(ProductDto? product)
    {
        if (product is null)
        {
            return;
        }

        bool confirmed = _confirmationService.Confirm(
            $"¿Estás seguro de que querés desactivar el producto '{product.Name}'?",
            "Confirmar desactivación");

        if (!confirmed)
        {
            return;
        }

        try
        {
            await _productService.DeactivateAsync(product.Id);

            if (EditingProductId == product.Id)
            {
                ClearForm();
            }

            FeedbackMessage = "Producto desactivado correctamente.";

            await LoadProductsAsync();
        }
        catch (InvalidOperationException ex)
        {
            FeedbackMessage = ex.Message;
        }
        catch (Exception)
        {
            FeedbackMessage = "No se pudo desactivar el producto.";
        }
    }

    private bool TryGetFormData(out ProductFormDto formData)
    {
        formData = new ProductFormDto();

        if (!TryParseDecimal(CostPriceText, out decimal costPrice) ||
            !TryParseDecimal(SalePriceText, out decimal salePrice) ||
            !TryParseDecimal(StockText, out decimal stock) ||
            !TryParseDecimal(MinimumStockText, out decimal minimumStock))
        {
            FeedbackMessage = "Verificá que los valores numéricos sean válidos.";
            return false;
        }

        formData = new ProductFormDto
        {
            Name = Name,
            Barcode = Barcode,
            CostPrice = costPrice,
            SalePrice = salePrice,
            Stock = stock,
            MinimumStock = minimumStock,
            CategoryId = SelectedCategoryId
        };

        return true;
    }

    private static bool TryParseDecimal(
        string value,
        out decimal result)
    {
        return decimal.TryParse(
            value,
            NumberStyles.Number,
            CultureInfo.CurrentCulture,
            out result);
    }

    private static string FormatDecimal(decimal value)
    {
        return value.ToString(
            "0.##",
            CultureInfo.CurrentCulture);
    }
}
