using Microsoft.Extensions.DependencyInjection;

using System.Windows.Controls;

using ThermoSense.Interfaces;
using ThermoSense.ViewModels.Roles;

namespace ThermoSense.Views.Roles;

public partial class RoleListControl : UserControl, IViewTitle
{
    public RoleListControl()
    {
        InitializeComponent();
        DataContext = App.Services.GetRequiredService<RoleListViewModel>();
    }

    public string Title => "Role List";
}
