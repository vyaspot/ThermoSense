using Microsoft.Extensions.DependencyInjection;

using System.Windows;
using System.Windows.Input;

using ThermoSense.ViewModels.Login;

namespace ThermoSense.Views.Login;

public partial class LoginWindow : Window
{
    public LoginWindow()
    {
        InitializeComponent();

        usernameTextbox.Input.Focus();

        var vm = App.Services.GetRequiredService<LoginViewModel>();
        vm.RequestFocusOnEmail += () => usernameTextbox.Input.Focus();
        DataContext = vm;
    }

    private void Window_MouseDown(object sender, MouseButtonEventArgs e)
    {
        if (e.LeftButton == MouseButtonState.Pressed)
        {
            DragMove();
        }
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        this.Close();
    }

    private void MinimizeButton_Click(object sender, RoutedEventArgs e)
    {
        this.WindowState = WindowState.Minimized;
    }
}
