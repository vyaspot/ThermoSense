using ThermoSense.ViewModels.Users;

using Microsoft.Extensions.DependencyInjection;

using System.Windows.Controls;
using ThermoSense.Interfaces;

namespace ThermoSense.Views.Users;

public partial class AddUserControl : UserControl, IViewTitle, ISetContentWidth
{
	public AddUserControl()
	{
		InitializeComponent();
		DataContext = App.Services.GetRequiredService<AddUserViewModel>();
	}

	public string Title => "User Management";

    public double ContentWidth => 350;
}