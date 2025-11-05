namespace ThermoSense.Services;

public interface IDialogService
{
    void ShowMessage(string message, string title = "Info");
    void ShowInfo(string message, string title = "Info");
    void ShowError(string message, string title = "Info");
    void ShowWarning(string message, string title = "Info");
    bool ShowConfirmation(string message, string title = "Confirm");
    bool ShowConfirmDelete(string message, string title = "Confirm");
}
