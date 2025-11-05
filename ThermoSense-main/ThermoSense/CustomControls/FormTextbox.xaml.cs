using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace ThermoSense.CustomControls;

public partial class FormTextbox : UserControl
{
    private readonly DispatcherTimer _debounceTimer;

    public FormTextbox()
    {
        InitializeComponent();

        _debounceTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(SearchDelay)
        };

        _debounceTimer.Tick += DebounceTimer_Tick;

        Input.TextChanged += Input_TextChanged;
    }

    public static readonly DependencyProperty PlaceholderProperty =
        DependencyProperty.Register(
            nameof(Placeholder),
            typeof(string),
            typeof(FormTextbox),
            new PropertyMetadata(string.Empty));

    public static readonly DependencyProperty IconSourceProperty =
        DependencyProperty.Register(
            nameof(IconSource),
            typeof(ImageSource),
            typeof(FormTextbox),
            new PropertyMetadata(null, OnIconSourceChanged));

    public static readonly DependencyProperty TextProperty =
        DependencyProperty.Register(
            nameof(Text),
            typeof(string),
            typeof(FormTextbox),
            new FrameworkPropertyMetadata(
                string.Empty,
                FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

    public static readonly DependencyProperty IconAlignmentProperty =
        DependencyProperty.Register(
            nameof(IconAlignment),
            typeof(HorizontalAlignment),
            typeof(FormTextbox),
            new PropertyMetadata(HorizontalAlignment.Left));

    public static readonly DependencyProperty SearchDelayProperty =
        DependencyProperty.Register(
            nameof(SearchDelay),
            typeof(int),
            typeof(FormTextbox),
            new PropertyMetadata(300, OnSearchDelayChanged));

    public static readonly DependencyProperty SearchCommandProperty =
        DependencyProperty.Register(
            nameof(SearchCommand),
            typeof(ICommand),
            typeof(FormTextbox),
            new PropertyMetadata(null));

    public string Placeholder
    {
        get => (string)GetValue(PlaceholderProperty);
        set => SetValue(PlaceholderProperty, value);
    }

    public ImageSource IconSource
    {
        get => (ImageSource)GetValue(IconSourceProperty);
        set => SetValue(IconSourceProperty, value);
    }

    private static void OnIconSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is FormTextbox textbox)
        {
            if (e.NewValue == null)
                textbox.TextPadding = new Thickness(4, 4, 10, 4);
            else
                textbox.TextPadding = new Thickness(28, 4, 10, 4);
        }
    }

    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public HorizontalAlignment IconAlignment
    {
        get => (HorizontalAlignment)GetValue(IconAlignmentProperty);
        set => SetValue(IconAlignmentProperty, value);
    }

    public int SearchDelay
    {
        get => (int)GetValue(SearchDelayProperty);
        set => SetValue(SearchDelayProperty, value);
    }

    public static readonly DependencyProperty PlaceholderForegroundProperty =
    DependencyProperty.Register(
        nameof(PlaceholderForeground),
        typeof(Brush),
        typeof(FormTextbox),
        new PropertyMetadata(null)
    );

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

    public ICommand SearchCommand
    {
        get => (ICommand)GetValue(SearchCommandProperty);
        set => SetValue(SearchCommandProperty, value);
    }

    public static readonly RoutedEvent SearchTextChangedEvent =
        EventManager.RegisterRoutedEvent(
            nameof(SearchTextChanged),
            RoutingStrategy.Bubble,
            typeof(RoutedEventHandler),
            typeof(FormTextbox));

    public event RoutedEventHandler SearchTextChanged
    {
        add => AddHandler(SearchTextChangedEvent, value);
        remove => RemoveHandler(SearchTextChangedEvent, value);
    }

    public static readonly RoutedEvent TextChangedEvent =
        EventManager.RegisterRoutedEvent(
            nameof(TextChanged),
            RoutingStrategy.Bubble,
            typeof(TextChangedEventHandler),
            typeof(FormTextbox));

    public event TextChangedEventHandler TextChanged
    {
        add => AddHandler(TextChangedEvent, value);
        remove => RemoveHandler(TextChangedEvent, value);
    }

    public static readonly RoutedEvent TextBoxFocusedEvent =
        EventManager.RegisterRoutedEvent(
            nameof(TextBoxFocused),
            RoutingStrategy.Bubble,
            typeof(RoutedEventHandler),
            typeof(FormTextbox));

    public event RoutedEventHandler TextBoxFocused
    {
        add => AddHandler(TextBoxFocusedEvent, value);
        remove => RemoveHandler(TextBoxFocusedEvent, value);
    }

    public static readonly DependencyProperty TextPaddingProperty =
    DependencyProperty.Register(
        nameof(TextPadding),
        typeof(Thickness),
        typeof(FormTextbox),
        new PropertyMetadata(new Thickness(4, 4, 20, 4)));

    public Thickness TextPadding
    {
        get => (Thickness)GetValue(TextPaddingProperty);
        set => SetValue(TextPaddingProperty, value);
    }

    private void Input_TextChanged(object sender, TextChangedEventArgs e)
    {
        Text = Input.Text;

        bool hasText = !string.IsNullOrEmpty(Text);
        bool showClearButton = hasText && (IconAlignment == HorizontalAlignment.Left || IconAlignment == HorizontalAlignment.Center);

        ClearButton.Visibility = showClearButton ? Visibility.Visible : Visibility.Hidden;
        PlaceholderTextBlock.Visibility = hasText ? Visibility.Hidden : Visibility.Visible;

        RaiseEvent(new TextChangedEventArgs(TextChangedEvent, e.UndoAction, e.Changes));

        _debounceTimer.Stop();
        _debounceTimer.Start();
    }

    private void Input_GotFocus(object sender, RoutedEventArgs e)
    {
        RaiseEvent(new RoutedEventArgs(TextBoxFocusedEvent));
    }

    private void DebounceTimer_Tick(object? sender, EventArgs e)
    {
        _debounceTimer.Stop();

        RaiseEvent(new RoutedEventArgs(SearchTextChangedEvent));

        if (SearchCommand != null && SearchCommand.CanExecute(Text))
        {
            SearchCommand.Execute(Text);
        }
    }

    private static void OnSearchDelayChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is FormTextbox textbox && textbox._debounceTimer != null)
        {
            textbox._debounceTimer.Interval = TimeSpan.FromMilliseconds((int)e.NewValue);
        }
    }

    private void ClearButton_Click(object sender, RoutedEventArgs e)
    {
        Input.Clear();
        Input.Focus();
    }
}