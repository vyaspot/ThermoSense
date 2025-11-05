using System.ComponentModel.DataAnnotations;
using System.Windows;

using ThermoSense.Commands;
using ThermoSense.Services;
using ThermoSense.Validations;
using ThermoSense.Views.Main;

namespace ThermoSense.ViewModels.Login;

public class LoginViewModel : BaseViewModel
{
    private readonly IUserService _userService;

    private string _email = string.Empty;
    private string _password = string.Empty;
    private bool _isBusy;

    public event Action? RequestFocusOnEmail;

    public RelayCommand LoginCommand { get; }
    public RelayCommand CancelCommand { get; }


    public LoginViewModel(IUserService userService)
    {
        _userService = userService;

        LoginCommand = new RelayCommand(LoginAsync, CanLogin);
        CancelCommand = new RelayCommand(ResetAndFocus);
    }

    [Required]
    [EmailAddress]
    public string Email
    {
        get => _email;
        set => SetProperty(ref _email, value, onChanged: () =>
        {
            ValidateProperty(value, nameof(Email));
            LoginCommand.RaiseCanExecuteChanged();
        });
    }

    [Required]
    [DataType(DataType.Password)]
    [StringLength(50, MinimumLength = 8)]
    [PasswordComplexity]
    public string Password
    {
        get => _password;
        set => SetProperty(ref _password, value, onChanged: () =>
        {
            ValidateProperty(value);
            LoginCommand.RaiseCanExecuteChanged();
        });
    }

    public bool IsBusy
    {
        get => _isBusy;
        set => SetProperty(ref _isBusy, value, onChanged: () => LoginCommand.RaiseCanExecuteChanged());
    }

    private bool CanLogin()
    {
        //return !IsBusy &&
        //       !HasErrors &&
        //       !string.IsNullOrWhiteSpace(Email) &&
        //       !string.IsNullOrWhiteSpace(Password);

        return true; // for the testing
    }

    private async Task LoginAsync()
    {
        Email = "admin@info.com";
        //Email = "user@info.com";
        Password = "Admin@123";

        ValidateAllProperties();
        if (HasErrors) return;

        IsBusy = true;
        try
        {
            var authenticatedUser = await _userService.AuthenticateAsync(Email, Password);
            if (authenticatedUser != null)
            {
                ShowMainWindow();
            }
            else
            {
                ClearErrors(nameof(Password));
                AddError(nameof(Password), "Username/Password is not valid.");
            }
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task ResetAndFocus()
    {
        Email = string.Empty;
        Password = string.Empty;

        ClearAllErrors();

        RequestFocusOnEmail?.Invoke();

        await Task.CompletedTask;
    }

    private static void ShowMainWindow()
    {
        Application.Current.Dispatcher.Invoke(() =>
        {
            var mainWindow = new MainWindow();
            Application.Current.MainWindow = mainWindow;
            mainWindow.Show();

            foreach (Window window in Application.Current.Windows)
            {
                if (window != mainWindow)
                {
                    window.Close();
                }
            }
        });
    }
}
