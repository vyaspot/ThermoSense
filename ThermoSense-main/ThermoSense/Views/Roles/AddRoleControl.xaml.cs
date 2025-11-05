using ThermoSense.ViewModels.Roles;

using Microsoft.Extensions.DependencyInjection;

using System.Windows.Controls;
using ThermoSense.Interfaces;

namespace ThermoSense.Views.Roles;

public partial class AddRoleControl : UserControl, IViewTitle
{
    public AddRoleControl()
    {
        InitializeComponent();
        DataContext = App.Services.GetRequiredService<AddRoleViewModel>();
    }

    public string Title => "Role Management";
}
