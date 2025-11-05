using Microsoft.Extensions.DependencyInjection;

using System.Windows.Controls;

using ThermoSense.Interfaces;
using ThermoSense.ViewModels.Users;

namespace ThermoSense.Views.Users;

public partial class UserListControl : UserControl, IViewTitle
{

    public UserListControl()
    {
        InitializeComponent();

        DataContext = App.Services.GetRequiredService<UserListViewModel>();
    }

    public string Title => "User Management";
}
