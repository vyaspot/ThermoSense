using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ThermoSense.CustomControls;

public partial class FormCombobox : UserControl
{
	public FormCombobox()
	{
		InitializeComponent();
		UpdateTextMargin(IconSource);
	}

	public static readonly DependencyProperty ItemsSourceProperty =
		DependencyProperty.Register(nameof(ItemsSource), typeof(object), typeof(FormCombobox), new PropertyMetadata(null));

	public object ItemsSource
	{
		get => GetValue(ItemsSourceProperty);
		set => SetValue(ItemsSourceProperty, value);
	}

	public static readonly DependencyProperty SelectedItemProperty =
		DependencyProperty.Register(nameof(SelectedItem), typeof(object), typeof(FormCombobox),
			new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

	public object SelectedItem
	{
		get => GetValue(SelectedItemProperty);
		set => SetValue(SelectedItemProperty, value);
	}

	public static readonly DependencyProperty DisplayMemberPathProperty =
		DependencyProperty.Register(nameof(DisplayMemberPath), typeof(string), typeof(FormCombobox), new PropertyMetadata(null));

	public string DisplayMemberPath
	{
		get => (string)GetValue(DisplayMemberPathProperty);
		set => SetValue(DisplayMemberPathProperty, value);
	}

	public static readonly DependencyProperty IconSourceProperty =
		DependencyProperty.Register(
			nameof(IconSource),
			typeof(ImageSource),
			typeof(FormCombobox),
			new PropertyMetadata(null, OnIconSourceChanged));

	public ImageSource IconSource
	{
		get => (ImageSource)GetValue(IconSourceProperty);
		set => SetValue(IconSourceProperty, value);
	}

	private static void OnIconSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is FormCombobox combobox)
		{
			combobox.UpdateTextMargin(e.NewValue);
		}
	}

	public static readonly DependencyProperty PlaceholderForegroundProperty =
		DependencyProperty.Register(nameof(PlaceholderForeground), typeof(Brush), typeof(FormCombobox), new PropertyMetadata(null));

	public Brush PlaceholderForeground
	{
		get => (Brush)GetValue(PlaceholderForegroundProperty);
		set => SetValue(PlaceholderForegroundProperty, value);
	}

	public new Brush Foreground
	{
		get => (Brush)GetValue(ForegroundProperty);
		set => SetValue(ForegroundProperty, value);
	}

	public static readonly DependencyProperty TextMargingProperty =
	DependencyProperty.Register(
		nameof(TextMarging),
		typeof(Thickness),
		typeof(FormCombobox),
		new PropertyMetadata(new Thickness(4, 0, 10, 0)));

	public Thickness TextMarging
	{
		get => (Thickness)GetValue(TextMargingProperty);
		set => SetValue(TextMargingProperty, value);
	}

	private void UpdateTextMargin(object? iconSource)
	{
		TextMarging = iconSource == null
			? new Thickness(4, 0, 10, 0)
			: new Thickness(28, 0, 10, 0);
	}
}
