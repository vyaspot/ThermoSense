using System.Windows;
using System.Windows.Input;

namespace ThermoSense.Views.ReplaceDialog;

public partial class ReplaceDialogWindow : Window
{
    public ReplaceDialogWindow(object viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }

    private void DragWindow(object sender, MouseButtonEventArgs e)
    {
        if (e.LeftButton == MouseButtonState.Pressed)
            this.DragMove();
    }
}