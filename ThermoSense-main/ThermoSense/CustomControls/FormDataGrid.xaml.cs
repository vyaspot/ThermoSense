using System.Collections;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;

namespace ThermoSense.CustomControls;

public partial class FormDataGrid : UserControl
{
    public FormDataGrid()
    {
        InitializeComponent();
        this.Loaded += AppDataGrid_Loaded;
    }

    private void AppDataGrid_Loaded(object sender, RoutedEventArgs e)
    {
        GenerateColumns();
    }

    public static readonly DependencyProperty ItemsSourceProperty =
        DependencyProperty.Register(nameof(ItemsSource), typeof(IEnumerable), typeof(FormDataGrid),
            new PropertyMetadata(null, OnItemsSourceChanged));

    public IEnumerable ItemsSource
    {
        get => (IEnumerable)GetValue(ItemsSourceProperty);
        set => SetValue(ItemsSourceProperty, value);
    }

    public static readonly DependencyProperty SelectedItemProperty =
        DependencyProperty.Register(nameof(SelectedItem), typeof(object), typeof(FormDataGrid), new PropertyMetadata(null));

    public object SelectedItem
    {
        get => GetValue(SelectedItemProperty);
        set => SetValue(SelectedItemProperty, value);
    }

    public static readonly DependencyProperty IsEditingProperty =
    DependencyProperty.Register(nameof(IsEditing), typeof(bool), typeof(FormDataGrid), new PropertyMetadata(false));

    public bool IsEditing
    {
        get => (bool)GetValue(IsEditingProperty);
        set => SetValue(IsEditingProperty, value);
    }

    public static readonly DependencyProperty EditCommandProperty =
    DependencyProperty.Register(nameof(EditCommand), typeof(ICommand), typeof(FormDataGrid), new PropertyMetadata(null));

    public ICommand EditCommand
    {
        get => (ICommand)GetValue(EditCommandProperty);
        set => SetValue(EditCommandProperty, value);
    }

    public static readonly DependencyProperty DeleteCommandProperty =
        DependencyProperty.Register(nameof(DeleteCommand), typeof(ICommand), typeof(FormDataGrid), new PropertyMetadata(null));

    public ICommand DeleteCommand
    {
        get => (ICommand)GetValue(DeleteCommandProperty);
        set => SetValue(DeleteCommandProperty, value);
    }


    public static readonly DependencyProperty DynamicHeightProperty =
        DependencyProperty.Register(nameof(DynamicHeight), typeof(double), typeof(FormDataGrid), new PropertyMetadata(double.NaN));

    public double DynamicHeight
    {
        get => (double)GetValue(DynamicHeightProperty);
        set => SetValue(DynamicHeightProperty, value);
    }

    public static readonly DependencyProperty DynamicWidthProperty =
        DependencyProperty.Register(nameof(DynamicWidth), typeof(double), typeof(FormDataGrid), new PropertyMetadata(double.NaN));

    public double DynamicWidth
    {
        get => (double)GetValue(DynamicWidthProperty);
        set => SetValue(DynamicWidthProperty, value);
    }

    public static readonly DependencyProperty HeaderColumnsProperty =
        DependencyProperty.Register(nameof(HeaderColumns), typeof(string), typeof(FormDataGrid), new PropertyMetadata(null, OnItemsSourceChanged));

    public string HeaderColumns
    {
        get => (string)GetValue(HeaderColumnsProperty);
        set => SetValue(HeaderColumnsProperty, value);
    }

    private static void OnItemsSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is FormDataGrid control)
        {
            // Generate columns only once unless header layout changes
            if (!HasSameHeaders(control))
            {
                control.GenerateColumns();
                control._columnsGenerated = true;
            }

            // Just update the grid's ItemsSource (no column rebuild)
            control.DynamicGrid.ItemsSource = control.ItemsSource;
        }
    }

    private void GenerateColumns()
    {
        DynamicGrid.Columns.Clear();

        var firstItem = ItemsSource?.Cast<object>()?.FirstOrDefault();

        if (string.IsNullOrWhiteSpace(HeaderColumns))
            return;

        var headers = HeaderColumns.Split(',')
                                .Select(h => h.Trim())
                                .Where(h => !string.IsNullOrWhiteSpace(h))
                                .ToList();

        // If no items, just create columns based on headers
        if (firstItem == null)
        {
            for (int i = 0; i < headers.Count; i++)
            {
                var header = headers[i];

                string headerText;
                if (header.Contains(':'))
                {
                    var parts = header.Split([':'], 2);
                    headerText = parts[0].Trim();
                }
                else
                {
                    headerText = header.Trim();
                }

                Binding binding;
                DataGridTextColumn column;

                if (header.Equals("Sn", StringComparison.OrdinalIgnoreCase))
                {
                    binding = new Binding("Sn");
                    column = new DataGridTextColumn
                    {
                        Header = headerText,
                        Binding = binding,
                        Width = DataGridLength.Auto,
                        IsReadOnly = true
                    };
                }
                else
                {
                    binding = new Binding(headerText);
                    column = new DataGridTextColumn
                    {
                        Header = headerText,
                        Binding = binding,
                        Width = new DataGridLength(1, DataGridLengthUnitType.Star),
                        IsReadOnly = true
                    };
                }

                DynamicGrid!.Columns.Add(column);
            }

            if (ShowActions)
            {
                var templateColumn = new DataGridTemplateColumn
                {
                    Header = "ACTIONS",
                    CellTemplate = (DataTemplate)this.Resources["ActionTemplate"],
                    Width = DataGridLength.Auto, // charlength=60
                    IsReadOnly = true
                };
                DynamicGrid.Columns.Add(templateColumn);
            }

            DynamicGrid.Width = 500;
            DynamicGrid.Height = 30;
            _columnsGenerated = false;
            return;
        }

        var firstItemType = firstItem.GetType();
        var itemProperty = TypeDescriptor.GetProperties(firstItemType).Find("Item", true);
        var itemType = itemProperty?.PropertyType;

        for (int i = 0; i < headers.Count; i++)
        {
            var header = headers[i];

            // Create header from aliase
            string headerText, bindingPath;
            if (header.Contains(':'))
            {
                var parts = header.Split([':'], 2);
                headerText = parts[0].Trim();
                bindingPath = parts[1].Trim();
            }
            else
            {
                headerText = header.Trim();
                bindingPath = headerText;
            }


            Binding binding;
            DataGridTextColumn column;

            if (header.Equals("Sn", StringComparison.OrdinalIgnoreCase))
            {
                binding = new Binding("Sn");
                column = new DataGridTextColumn
                {
                    Header = headerText,
                    Binding = binding,
                    Width = DataGridLength.Auto,
                    IsReadOnly = true
                };
            }
            else if (itemType != null && TypeDescriptor.GetProperties(itemType).Find(bindingPath, true) is PropertyDescriptor nestedProp)
            {
                int snIndex = headers.FindIndex(h => h.Equals("Sn", StringComparison.OrdinalIgnoreCase));

                binding = new Binding($"Item.{nestedProp.Name}");

                if (headers.Count > 3 && snIndex >= 0 && i == snIndex + 1)
                {
                    column = new DataGridTextColumn
                    {
                        Header = headerText,
                        Binding = binding,
                        Width = DataGridLength.Auto,
                        IsReadOnly = true
                    };
                }
                else
                {
                    column = new DataGridTextColumn
                    {
                        Header = headerText,
                        Binding = binding,
                        Width = new DataGridLength(1, DataGridLengthUnitType.Star),
                        IsReadOnly = true
                    };
                }
            }
            else
            {
                continue;
            }

            DynamicGrid.Columns.Add(column);
        }

        if (ShowActions)
        {
            var templateColumn = new DataGridTemplateColumn
            {
                Header = "ACTIONS",
                CellTemplate = (DataTemplate)this.Resources["ActionTemplate"],
                //Width = DataGridLength.Auto, // charlength=60
                Width = new DataGridLength(1, DataGridLengthUnitType.Auto),
                IsReadOnly = true
            };
            DynamicGrid.Columns.Add(templateColumn);
        }

        if (ShowAppointment)
        {
            var templateColumn = new DataGridTemplateColumn
            {
                Header = "APPOINTMENT",
                CellTemplate = (DataTemplate)this.Resources["AppointmentTemplate"],
                Width = DataGridLength.Auto,
                IsReadOnly = true
            };
            DynamicGrid.Columns.Add(templateColumn);
        }
    }

    public bool ShowActions { get; set; } = true;
    public bool ShowAppointment { get; set; } = false;

    private bool _columnsGenerated = false;
    private const double ActionsColumnWidth = 70;

    // Helper to detect if we need to regenerate columns
    private static bool HasSameHeaders(FormDataGrid control)
    {
        if (!control._columnsGenerated) return false;

        var headers = control.HeaderColumns?.Split(',')
            .Select(h => h.Trim())
            .Where(h => !string.IsNullOrWhiteSpace(h))
            .ToList() ?? [];

        // +1 for Actions column if ShowActions = true
        int expectedCount = headers.Count + (control.ShowActions ? 1 : 0);

        return control.DynamicGrid.Columns.Count == expectedCount;
    }
}