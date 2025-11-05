using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace ThermoSense.CustomControls;

public partial class RibbonButton : UserControl
{
    public RibbonButton()
    {
        InitializeComponent();
    }

    public string KeyTip
    {
        get => (string)GetValue(KeyTipProperty);
        set => SetValue(KeyTipProperty, value);
    }
    public static readonly DependencyProperty KeyTipProperty =
        DependencyProperty.Register(nameof(KeyTip), typeof(string), typeof(RibbonButton), new PropertyMetadata(""));

    public string Label
    {
        get => (string)GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }
    public static readonly DependencyProperty LabelProperty =
        DependencyProperty.Register(nameof(Label), typeof(string), typeof(RibbonButton), new PropertyMetadata("", OnLabelOrToolTipChanged));

    public new string ToolTip
    {
        get => (string)GetValue(ToolTipProperty);
        set => SetValue(ToolTipProperty, value);
    }
    public static readonly new DependencyProperty ToolTipProperty =
        DependencyProperty.Register(nameof(ToolTip), typeof(string), typeof(RibbonButton), new PropertyMetadata("", OnLabelOrToolTipChanged));

    private static void OnLabelOrToolTipChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var control = (RibbonButton)d;
        // Fallback: if ToolTip is null or empty, use Label
        if (string.IsNullOrWhiteSpace(control.ToolTip))
        {
            control.SetValue(ToolTipProperty, control.Label);
        }
    }

    public double ButtonWidth
    {
        get => (double)GetValue(ButtonWidthProperty);
        set => SetValue(ButtonWidthProperty, value);
    }
    public static readonly DependencyProperty ButtonWidthProperty =
        DependencyProperty.Register(nameof(ButtonWidth), typeof(double), typeof(RibbonButton), new PropertyMetadata(double.NaN));

    public double ButtonHeight
    {
        get => (double)GetValue(ButtonHeightProperty);
        set => SetValue(ButtonHeightProperty, value);
    }
    public static readonly DependencyProperty ButtonHeightProperty =
        DependencyProperty.Register(nameof(ButtonHeight), typeof(double), typeof(RibbonButton), new PropertyMetadata(60.0));

    public Thickness ButtonMargin
    {
        get => (Thickness)GetValue(ButtonMarginProperty);
        set => SetValue(ButtonMarginProperty, value);
    }
    public static readonly DependencyProperty ButtonMarginProperty =
        DependencyProperty.Register(nameof(ButtonMargin), typeof(Thickness), typeof(RibbonButton), new PropertyMetadata(new Thickness(0, 0, 4, 0)));

    public ICommand Command
    {
        get => (ICommand)GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }
    public static readonly DependencyProperty CommandProperty =
        DependencyProperty.Register(nameof(Command), typeof(ICommand), typeof(RibbonButton), new PropertyMetadata(null));

    public BitmapImage SmallImageSource
    {
        get => (BitmapImage)GetValue(SmallImageSourceProperty);
        set => SetValue(SmallImageSourceProperty, value);
    }
    public static readonly DependencyProperty SmallImageSourceProperty =
        DependencyProperty.Register(nameof(SmallImageSource), typeof(BitmapImage), typeof(RibbonButton), new PropertyMetadata(null));

    public BitmapImage LargeImageSource
    {
        get => (BitmapImage)GetValue(LargeImageSourceProperty);
        set => SetValue(LargeImageSourceProperty, value);
    }
    public static readonly DependencyProperty LargeImageSourceProperty =
        DependencyProperty.Register(nameof(LargeImageSource), typeof(BitmapImage), typeof(RibbonButton), new PropertyMetadata(null));

}