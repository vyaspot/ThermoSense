using System.Windows;
using System.Windows.Controls;

namespace ThermoSense.CustomControls;

public partial class ErrorTextBlock : UserControl
{
	public ErrorTextBlock() => InitializeComponent();

	public static readonly DependencyProperty TargetControlProperty =
		DependencyProperty.Register(
			nameof(TargetControl),
			typeof(Control),
			typeof(ErrorTextBlock),
			new PropertyMetadata(null));

	public Control? TargetControl
	{
		get => (Control?)GetValue(TargetControlProperty);
		set => SetValue(TargetControlProperty, value);
	}
}