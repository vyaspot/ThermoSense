using System.Collections.ObjectModel;
using System.Windows;

using ThermoSense.Commands;

namespace ThermoSense.ViewModels.ReplaceDialog;

public class ReplaceDialogViewModel<T> : BaseViewModel where T : class
{
    public string DisplayMemberPath { get; }
    private string _entityName;

    public string EntityName
    {
        get => _entityName;
        set
        {
            if (SetProperty(ref _entityName, value))
            {
                OnPropertyChanged(nameof(DisplayEntityName));
                OnPropertyChanged(nameof(DeleteInfoTitle));
            }
        }
    }

    public string DisplayEntityName => $"➜ {EntityName}";

    public string DeleteInfoTitle =>
        $"Are you sure you want to delete the {typeof(T).Name}?\n" +
        $"Users must be reassigned before removing this role.";

    public ObservableCollection<T> Items { get; } = [];

    private T? _selectedReplacement;
    public T? SelectedReplacement
    {
        get => _selectedReplacement;
        set => SetProperty(ref _selectedReplacement, value);
    }

    public bool HasItems => Items.Count > 0;

    public RelayCommand ConfirmCommand { get; }
    public RelayCommand CancelCommand { get; }

    public ReplaceDialogViewModel(IEnumerable<T> items, string displayMemberPath)
    {
        Items = new ObservableCollection<T>(items);
        DisplayMemberPath = displayMemberPath;

        // Default entity name
        _entityName = typeof(T).Name;

        ConfirmCommand = new RelayCommand(
            async param =>
            {
                if (param is Window w)
                {
                    w.DialogResult = true;
                }

                await Task.CompletedTask;
            },
            _ => SelectedReplacement != null
        );

        CancelCommand = new RelayCommand(
            async param =>
            {
                if (param is Window w)
                {
                    w.DialogResult = false;
                    w.Close();
                }

                await Task.CompletedTask;
            }
        );
    }
}
