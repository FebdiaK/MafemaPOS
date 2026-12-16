using System.Collections.ObjectModel;

namespace MafemaPOS.WPF.ViewModels;

public class CategoryTreeItemViewModel
{
    public int Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public ObservableCollection<CategoryTreeItemViewModel> Children { get; }
        = new();
}