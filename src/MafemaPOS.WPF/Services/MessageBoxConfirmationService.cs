using System.Windows;

namespace MafemaPOS.WPF.Services;

public class MessageBoxConfirmationService : IConfirmationService
{
    public bool Confirm(string message, string title)
    {
        return MessageBox.Show(
            message,
            title,
            MessageBoxButton.YesNo,
            MessageBoxImage.Question) == MessageBoxResult.Yes;
    }
}