using System.Windows;

namespace ThermoSense.Services;

public class DialogService : IDialogService
{
    public void ShowError(string message, string title = "Info")
    {
        MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Error);
    }

    public void ShowInfo(string message, string title = "Info")
    {
        ShowMessage(message, title);
    }

    public void ShowMessage(string message, string title = "Info")
    {
        MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Information);
    }

    public void ShowWarning(string message, string title = "Info")
    {
        MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Exclamation);
    }

    public bool ShowConfirmation(string message, string title = "Confirm")
    {
        var result = MessageBox.Show(message, title, MessageBoxButton.YesNo, MessageBoxImage.Question);
        return result == MessageBoxResult.Yes;
    }

    public bool ShowConfirmDelete(string message, string title = "Confirm")
    {
        var result = MessageBox.Show(message, title, MessageBoxButton.YesNo, MessageBoxImage.Warning);
        return result == MessageBoxResult.Yes;
    }
}
