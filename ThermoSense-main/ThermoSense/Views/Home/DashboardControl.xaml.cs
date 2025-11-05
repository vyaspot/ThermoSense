using Microsoft.Extensions.DependencyInjection;

using System.Windows.Controls;

using ThermoSense.Interfaces;
using ThermoSense.ViewModels.Home;

namespace ThermoSense.Views.Home;

public partial class DashboardControl : UserControl, IViewTitle, ISetContentWidth
{
    public DashboardControl()
    {
        InitializeComponent();
        DataContext = App.Services.GetRequiredService<HomeViewModel>();
    }

    public string Title => "Home";

    public double ContentWidth => 300;
}
