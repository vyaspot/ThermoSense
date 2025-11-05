using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

using ThermoSense.Models;

namespace ThermoSense.CustomControls;

public partial class Navigator : UserControl
{
    public Navigator()
    {
        InitializeComponent();
    }

    public static readonly DependencyProperty CurrentPageProperty =
        DependencyProperty.Register(
            nameof(CurrentPage),
            typeof(int),
            typeof(Navigator),
            new PropertyMetadata(1, OnPageChanged));

    public static readonly DependencyProperty TotalPagesProperty =
        DependencyProperty.Register(
            nameof(TotalPages),
            typeof(int),
            typeof(Navigator),
            new PropertyMetadata(1, OnPageChanged));

    public static readonly DependencyProperty GoToPageCommandProperty =
        DependencyProperty.Register(
            nameof(GoToPageCommand),
            typeof(ICommand),
            typeof(Navigator));

    public static readonly DependencyProperty PrevPageCommandProperty =
        DependencyProperty.Register(
            nameof(PrevPageCommand),
            typeof(ICommand),
            typeof(Navigator));

    public static readonly DependencyProperty NextPageCommandProperty =
        DependencyProperty.Register(
            nameof(NextPageCommand),
            typeof(ICommand),
            typeof(Navigator));

    public static readonly DependencyProperty CanGoPrevProperty =
        DependencyProperty.Register(
            nameof(CanGoPrev),
            typeof(bool),
            typeof(Navigator));

    public static readonly DependencyProperty CanGoNextProperty =
        DependencyProperty.Register(
            nameof(CanGoNext),
            typeof(bool),
            typeof(Navigator));

    public int CurrentPage
    {
        get => (int)GetValue(CurrentPageProperty);
        set => SetValue(CurrentPageProperty, value);
    }

    public int TotalPages
    {
        get => (int)GetValue(TotalPagesProperty);
        set => SetValue(TotalPagesProperty, value);
    }

    public ICommand GoToPageCommand
    {
        get => (ICommand)GetValue(GoToPageCommandProperty);
        set => SetValue(GoToPageCommandProperty, value);
    }

    public ICommand PrevPageCommand
    {
        get => (ICommand)GetValue(PrevPageCommandProperty);
        set => SetValue(PrevPageCommandProperty, value);
    }

    public ICommand NextPageCommand
    {
        get => (ICommand)GetValue(NextPageCommandProperty);
        set => SetValue(NextPageCommandProperty, value);
    }

    public bool CanGoPrev
    {
        get => (bool)GetValue(CanGoPrevProperty);
        set => SetValue(CanGoPrevProperty, value);
    }

    public bool CanGoNext
    {
        get => (bool)GetValue(CanGoNextProperty);
        set => SetValue(CanGoNextProperty, value);
    }

    public ObservableCollection<PagingNavigator> PageNumbersToDisplay { get; } =
    [
        new PagingNavigator(1,1)
    ];

    private static void OnPageChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is Navigator control)
        {
            control.UpdatePageNumbers();
        }
    }

    private void UpdatePageNumbers()
    {
        PageNumbersToDisplay.Clear();

        if (TotalPages <= 0)
            return;

        void Add(int page)
        {
            if (!PageNumbersToDisplay.Any(p => p.Page == page))
                PageNumbersToDisplay.Add(new PagingNavigator(page, CurrentPage));
        }

        void AddEllipsis()
        {
            PageNumbersToDisplay.Add(PagingNavigator.Ellipsis());
        }

        const int maxVisiblePages = 5;
        const int sidePages = 1;

        if (TotalPages <= maxVisiblePages)
        {
            for (int i = 1; i <= TotalPages; i++)
                Add(i);
            return;
        }

        Add(1); // Always show first page

        // Left-side ellipsis
        if (CurrentPage > sidePages + 2)
        {
            AddEllipsis();
        }
        else
        {
            for (int i = 2; i < CurrentPage; i++)
            {
                Add(i);
            }
        }

        // Current page and its neighbors
        for (int i = CurrentPage - sidePages; i <= CurrentPage + sidePages; i++)
        {
            if (i > 1 && i < TotalPages)
            {
                Add(i);
            }
        }

        // Right-side ellipsis
        if (CurrentPage < TotalPages - (sidePages + 1))
        {
            AddEllipsis();
        }
        else
        {
            for (int i = CurrentPage + 1; i < TotalPages; i++)
            {
                Add(i);
            }
        }

        Add(TotalPages); // Always show last page
    }

}