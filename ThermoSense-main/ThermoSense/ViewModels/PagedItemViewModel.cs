using System.Collections.ObjectModel;

using ThermoSense.Commands;
using ThermoSense.Enums;
using ThermoSense.Extensions;
using ThermoSense.Models;
using ThermoSense.Notifications;
using ThermoSense.Services;
using ThermoSense.Services.DbService;

namespace ThermoSense.ViewModels;

public abstract class PagedItemViewModel<T> : BaseViewModel, IDisposable where T : class
{
    protected readonly IDbService _db;
    protected readonly IDialogService _dialogService;


    protected PagedItemViewModel(IDbService db, IDialogService dialogService)
    {
        _db = db;
        _dialogService = dialogService;


        // Initialize commands
        PrevPageCommand = new RelayCommand(() =>
        {
            if (CanGoPrev) CurrentPage--;
            return Task.CompletedTask;
        });

        NextPageCommand = new RelayCommand(() =>
        {
            if (CanGoNext) CurrentPage++;
            return Task.CompletedTask;
        });

        GoToPageCommand = new RelayCommand(page =>
        {
            if (page is int p && p >= 1 && p <= TotalPages)
                CurrentPage = p;
            return Task.CompletedTask;
        });

        EditCommand = new RelayCommand(async (item) => await EditAsync((T)item!), item => item is T);

        DeleteCommand = new RelayCommand(async (item) => await DeleteAsync((T)item!), item => item is T);

        SearchCommand = new RelayCommand(LoadItemAsync);

        //AppointmentCommand = new RelayCommand(async (item) => await MakeAppointmentAsync((T)item!), item => item is T);

        // Subscribe to messages
        Messenger.Instance.Subscribe<ItemSavedMessage>(OnItemSaved);
        Messenger.Instance.Subscribe<ContentWidowSize>(OnWindowSizeChanged);
        Messenger.Instance.Subscribe<ItemSelectedMessage<T>>(OnEditCancel);
        Messenger.Instance.Subscribe<ItemUpdatedMessage>(OnItemEdit);
    }


    // Commands
    public RelayCommand EditCommand { get; }
    public RelayCommand DeleteCommand { get; }
    public RelayCommand PrevPageCommand { get; }
    public RelayCommand NextPageCommand { get; }
    public RelayCommand GoToPageCommand { get; }
    public RelayCommand SearchCommand { get; }
    //public RelayCommand AppointmentCommand { get; }


    private int _currentPage;
    public int CurrentPage
    {
        get => _currentPage;
        set => SetProperty(ref _currentPage, value, onChanged: async () => await LoadItemAsync());
    }

    private bool _isEditing;
    public bool IsEditing
    {
        get => _isEditing;
        set => SetProperty(ref _isEditing, value);
    }

    private int _totalPages;
    public int TotalPages
    {
        get => _totalPages;
        set => SetProperty(ref _totalPages, value);
    }

    private T? _selectedItem;
    public T? SelectedItem
    {
        get => _selectedItem;
        set => SetProperty(ref _selectedItem, value, onChanged: () =>
        {
            EditCommand.RaiseCanExecuteChanged();
            DeleteCommand.RaiseCanExecuteChanged();
            OnPropertyChanged(nameof(SelectedItem));
        });
    }

    private ObservableCollection<PagingItem<T>> _items = [];
    public ObservableCollection<PagingItem<T>> Items
    {
        get => _items;
        set => SetProperty(ref _items, value);
    }

    public bool NoRecordsFound => Items.Count == 0;

    private int _totalRows;
    private string _searchQuery = string.Empty;
    public string SearchQuery
    {
        get => _searchQuery;
        set => SetProperty(ref _searchQuery, value);
    }

    private double _gridWidth;
    public double GridWidth
    {
        get => _gridWidth;
        set => SetProperty(ref _gridWidth, value);
    }

    private double _currentWindowWidth;
    private double _width;
    public double Width
    {
        get => _width;
        set => SetProperty(ref _width, value);
    }

    private double _height;
    public double Height
    {
        get => _height;
        set => SetProperty(ref _height, value);
    }

    private double _dataGridRowHeight = 30;
    public double DataGridRowHeight
    {
        get => _dataGridRowHeight;
        set => SetProperty(ref _dataGridRowHeight, value);
    }

    private int _pageSize = 5;
    public int PageSize
    {
        get => _pageSize;
        set => SetProperty(ref _pageSize, value);
    }

    private int _fullPageSize;
    private double _fullHeight;

    private ControlView _controlName = ControlView.None;

    public ControlView ControlName
    {
        get => _controlName;
        set => SetProperty(ref _controlName, value, onChanged: () => OnPropertyChanged());
    }

    private bool _controlViewShowHide = true;

    public bool ControlViewShowHide
    {
        get => _controlViewShowHide;
        set => SetProperty(ref _controlViewShowHide, value, onChanged: () => OnPropertyChanged());
    }

    public bool CanGoPrev => CurrentPage > 1;
    public bool CanGoNext => CurrentPage < TotalPages;


    private void OnEditCancel(ItemSelectedMessage<T> selected)
    {
        if (selected.Item == null)
        {
            SelectedItem = null;
            IsEditing = false;
        }
    }

    private void OnItemEdit(ItemUpdatedMessage message)
    {
        if (SelectedItem == null) return;

        var entity = Items.FirstOrDefault(x => x.Item == SelectedItem);

        if (entity == null) return;

        if (entity != null)
        {
            int index = Items.IndexOf(entity);

            Items.RemoveAt(index);
            Items.Insert(index, new PagingItem<T>
            (
                Sn: entity.Sn,
                Item: entity.Item
            ));

            // Refresh size of data grid after edit
            ContentWidowSize size = new(_currentWindowWidth, Height);
            OnWindowSizeChanged(size);
        }

        SelectedItem = null;
        IsEditing = false;
    }

    private async Task DeleteAsync(T item)
    {
        if (item == null) return;

        await OnItemDeleted(item);  // The complete deletion logic is implemented in the derived class

        Messenger.Instance.Publish(new ItemSavedMessage(false));
    }

    private async Task EditAsync(T item)
    {
        if (item == null) return;

        Messenger.Instance.Publish(new ShowControl(ControlViewShowHide, ControlName));

        SelectedItem = item;


        IsEditing = true;

        OnItemEditing(item); // Log entity selection for editing

        Messenger.Instance.Publish(new ItemSelectedMessage<T>(item));

        await Task.CompletedTask;
    }

    private static async Task MakeAppointmentAsync(T item)
    {
        if (item == null) return;

        Messenger.Instance.Publish(new ItemSelectedMessage<T>(item));

        await Task.CompletedTask;
    }

    protected abstract Task<PagedList<T>> FetchItemAsync(string query);

    protected virtual async Task LoadItemAsync()
    {
        var data = await FetchItemAsync(SearchQuery);

        // Fix invalid page scenarios
        if (data.PageNumber > data.TotalPages)
        {
            CurrentPage = data.TotalPages > 0 ? data.TotalPages : 1;
            data = await FetchItemAsync(SearchQuery);
        }

        _totalRows = data.TotalItemCount;
        TotalPages = data.TotalPages;
        CurrentPage = data.PageNumber == 0 ? 1 : data.PageNumber;

        Items = new ObservableCollection<PagingItem<T>>
        (
            data.Items!.Select((item, index) => new PagingItem<T>(
                Sn: (CurrentPage - 1) * _fullPageSize + index + 1,
                Item: item
            ))
        );

        RecalculateLayout(); // Width and Height with on current window size
    }

    public async void OnItemSaved(ItemSavedMessage message)
    {
        int itemOnPage = _totalRows % PageSize;

        if (message.IsNew)
        {
            // A new entity fills the current last page
            if (itemOnPage == 0)
            {
                TotalPages += 1;
            }

            if (CurrentPage != TotalPages)
            {
                CurrentPage = TotalPages;
                return;
            }
        }
        else
        {
            // A deletion makes the last page underfilled
            if (itemOnPage == 1)
            {
                TotalPages -= 1;
                CurrentPage = Math.Min(CurrentPage, TotalPages);
                return;
            }
        }

        await LoadItemAsync();
    }

    private void OnWindowSizeChanged(ContentWidowSize size)
    {
        _currentWindowWidth = size.Width;

        Width = Math.Max(size.Width, 500);
        Height = size.Height;

        PageSize = GetMaxVisibleRows();
        _fullHeight = GetDataGridHeight(PageSize);
        _fullPageSize = PageSize;

        RecalculateLayout(); // Width and Height changed on window resize

        _ = LoadItemAsync(); // Width and Height with refreshed data
    }

    private void RaiseLayoutPropertiesChanged()
    {
        OnPropertyChanged(nameof(Width));
        OnPropertyChanged(nameof(Height));
        OnPropertyChanged(nameof(GridWidth));
        OnPropertyChanged(nameof(NoRecordsFound));
        OnPropertyChanged(nameof(CanGoPrev));
        OnPropertyChanged(nameof(CanGoNext));
    }

    private int GetMaxVisibleRows()
    {
        double usable = _height - DataGridRowHeight;
        return DataGridRowHeight > 0 ? (int)(usable / DataGridRowHeight) : 0;
    }

    private double GetDataGridHeight(int rowCount)
    {
        return (DataGridRowHeight * rowCount) + DataGridRowHeight;
    }

    protected abstract Task OnItemDeleted(T item);

    protected abstract void OnItemEditing(T item);

    private void RecalculateLayout()
    {
        // Height and Width calculation
        if (!Items.Any())
        {
            // default size when no records
            Height = _dataGridRowHeight;
            Width = 500;
        }
        else
        {
            // Height calculation
            Height = (CurrentPage == TotalPages && Items.Count < _fullPageSize)
                ? GetDataGridHeight(Items.Count)
                : _fullHeight;

            // Width calculation
            int fieldLength = Items[0].Item.GetCharacterCount();
            fieldLength += 65; // Actions column

            GridWidth = Math.Max(fieldLength, 500);

            // Respect window width
            GridWidth = Width >= GridWidth ? GridWidth : Width;

            Width = GridWidth;
        }

        RaiseLayoutPropertiesChanged();
    }

    public void Dispose()
    {
        Messenger.Instance.Unsubscribe<ItemSavedMessage>(OnItemSaved);
        Messenger.Instance.Unsubscribe<ContentWidowSize>(OnWindowSizeChanged);
        Messenger.Instance.Unsubscribe<ItemSelectedMessage<T>>(OnEditCancel);
        Messenger.Instance.Unsubscribe<ItemUpdatedMessage>(OnItemEdit);

        GC.SuppressFinalize(this);
    }
}
