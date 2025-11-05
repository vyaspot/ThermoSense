using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ThermoSense.CustomControls;

public partial class FormPasswordBox : UserControl
{
	public FormPasswordBox()
	{
		InitializeComponent();
	}

	public static readonly DependencyProperty PlaceholderProperty =
		DependencyProperty.Register(
			nameof(Placeholder),
			typeof(string),
			typeof(FormPasswordBox),
			new PropertyMetadata(string.Empty)
		);

	public string Placeholder
	{
		get => (string)GetValue(PlaceholderProperty);
		set => SetValue(PlaceholderProperty, value);
	}

	public static readonly DependencyProperty PasswordProperty =
	DependencyProperty.Register(
		nameof(Password),
		typeof(string),
		typeof(FormPasswordBox),
		new FrameworkPropertyMetadata(string.Empty, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnPasswordPropertyChanged)
	);

	private static void OnPasswordPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is FormPasswordBox control && control.InputPassword.Password != (string)e.NewValue)
		{
			control.InputPassword.Password = (string)e.NewValue ?? "";
		}
	}

	public static readonly DependencyProperty IconSourceProperty =
					DependencyProperty.Register(
						nameof(IconSource),
						typeof(ImageSource),
						typeof(FormPasswordBox),
						new PropertyMetadata(null)
					);

	public static readonly DependencyProperty PlaceholderForegroundProperty =
					DependencyProperty.Register(
						nameof(PlaceholderForeground),
						typeof(Brush),
						typeof(FormPasswordBox),
						new PropertyMetadata(null)
					);

	public new Brush Foreground
	{
		get => (Brush)GetValue(ForegroundProperty);
		set => SetValue(ForegroundProperty, value);
	}


	public Brush PlaceholderForeground
	{
		get => (Brush)GetValue(PlaceholderForegroundProperty);
		set => SetValue(PlaceholderForegroundProperty, value);
	}

	public ImageSource IconSource
	{
		get => (ImageSource)GetValue(IconSourceProperty);
		set => SetValue(IconSourceProperty, value);
	}

	public string Password
	{
		get => (string)GetValue(PasswordProperty);
		set => SetValue(PasswordProperty, value);
	}

	private void InputPassword_PasswordChanged(object sender, RoutedEventArgs e)
	{
		Password = InputPassword.Password;

		PlaceholderTextBlock.Visibility = string.IsNullOrEmpty(InputPassword.Password)
			? Visibility.Visible
			: Visibility.Hidden;

		ClearButton.Visibility = string.IsNullOrEmpty(InputPassword.Password)
			? Visibility.Hidden
			: Visibility.Visible;
	}

	public static readonly RoutedEvent InputPasswordFocusedEvent =
		EventManager.RegisterRoutedEvent(
			nameof(InputPasswordFocused),
			RoutingStrategy.Bubble,
			typeof(RoutedEventHandler),
			typeof(FormTextbox));

	public event RoutedEventHandler InputPasswordFocused
	{
		add => AddHandler(InputPasswordFocusedEvent, value);
		remove => RemoveHandler(InputPasswordFocusedEvent, value);
	}

	private void InputPassword_GotFocus(object sender, RoutedEventArgs e)
	{
		RaiseEvent(new RoutedEventArgs(InputPasswordFocusedEvent));
	}

	private void ClearButton_Click(object sender, RoutedEventArgs e)
	{
		InputPassword.Clear();
		InputPassword.Focus();
	}
}
