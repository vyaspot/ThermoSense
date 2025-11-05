using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

using ThermoSense.Commands;
using ThermoSense.Enums;
using ThermoSense.Interfaces;
using ThermoSense.Notifications;
using ThermoSense.Services;
using ThermoSense.Views.Home;
using ThermoSense.Views.Roles;
using ThermoSense.Views.Users;

namespace ThermoSense.ViewModels.Main;

public class MainViewModel : BaseViewModel, IDisposable
{
    private UserControl? _mainContent;
    public UserControl? MainContent
    {
        get => _mainContent;
        set => SetProperty(ref _mainContent, value, onChanged: () =>
        {
            if (_mainContent is IViewTitle titledName)
            {
                ViewTitle = titledName.Title;
            }
        });
    }

    private string _viewTitle = "Dashboard";
    public string ViewTitle
    {
        get => _viewTitle;
        set => SetProperty(ref _viewTitle, value);
    }

    private UserControl? _sideContent;
    public UserControl? SideContent
    {
        get => _sideContent;
        set => SetProperty(ref _sideContent, value, onChanged: () =>
        {
            if (_sideContent is IViewTitle titledName)
            {
                ViewTitle = titledName.Title;
            }

            if (_sideContent is ISetContentWidth content)
            {
                SideContentWidth = content.ContentWidth;
            }
            else
            {
                SideContentWidth = 300; // default
            }

            OnPropertyChanged();
            SideContentChangedEvent?.Invoke(this, EventArgs.Empty);
        });
    }

    private UserControl? _sideContentTop;
    public UserControl? SideContentTop
    {
        get => _sideContentTop;
        set => SetProperty(ref _sideContentTop, value);
    }

    private string _statusMessage = "Ready";
    public string StatusMessage
    {
        get => _statusMessage;
        set => SetProperty(ref _statusMessage, value);
    }

    private bool _isBusy;
    public bool IsBusy
    {
        get => _isBusy;
        set => SetProperty(ref _isBusy, value);
    }

    private double _availableHeight;
    public double AvailableHeight
    {
        get => _availableHeight;
        set => SetProperty(ref _availableHeight, value);
    }

    private double _availableWidth;
    public double AvailableWidth
    {
        get => _availableWidth;
        set => SetProperty(ref _availableWidth, value);
    }

    private double _sideContentWidth;
    public double SideContentWidth
    {
        get => _sideContentWidth;
        set => SetProperty(ref _sideContentWidth, value, onChanged: () =>
        {

            SideContentTopWidth = value > 300
                ? value - 18
                : value;

            OnPropertyChanged();
        });
    }

    private double _sideContentTopWidth;
    public double SideContentTopWidth
    {
        get => _sideContentTopWidth;
        set => SetProperty(ref _sideContentTopWidth, value);
    }

    private double _borderThreshold = 30; // default
    public double BorderThreshold
    {
        get => _borderThreshold;
        set => SetProperty(ref _borderThreshold, value);
    }

    private bool _isAdminMenuVisible;
    public bool IsAdminMenuVisible
    {
        get => _isAdminMenuVisible;
        set => SetProperty(ref _isAdminMenuVisible, value, onChanged: () => OnPropertyChanged());
    }

    private string _totalRow = "0";
    public string TotalRow
    {
        get => _totalRow;
        set => SetProperty(ref _totalRow, value, onChanged: () => OnPropertyChanged());
    }

    private DispatcherTimer? _statusClearTimer;

    public RelayCommand HomeCommand { get; }
    public RelayCommand DashboardCommand { get; }

    public RelayCommand UserCommand { get; }
    public RelayCommand UserListCommand { get; }

    public RelayCommand RoleCommand { get; }
    public RelayCommand RoleListCommand { get; }


    public event EventHandler? SideContentChangedEvent;

    public IUserService _userService;


    public MainViewModel(IUserService userService)
    {
        _userService = userService;

        DashboardCommand = new RelayCommand(DashboardAsync);
        HomeCommand = new RelayCommand(HomeAsync);

        UserCommand = new RelayCommand(UserAsync);
        UserListCommand = new RelayCommand(UserListAsync);

        RoleCommand = new RelayCommand(RoleAsync);
        RoleListCommand = new RelayCommand(RoleListAsync);


        Messenger.Instance.Subscribe<StatusLog>(OnStatusLogReceived);
        Messenger.Instance.Subscribe<ShowControl>(OnShowHideContentReceived);
        Messenger.Instance.Subscribe<StatusRecord>(OnTotalRecordReceived);

        IsAdminMenuVisible = _userService.IsAdmin();

        _ = HomeAsync();
    }

    private void OnTotalRecordReceived(StatusRecord record)
    {
        if (record != null)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                TotalRow = $"{record.Showing} of {record.Total}";
            });
        }
    }

    private void OnShowHideContentReceived(ShowControl status)
    {
        UserControl? page = null;

        if (status.Show)
        {
            page = status.ControlName switch
            {
                ControlView.None => null,
                ControlView.User => new AddUserControl(),
                ControlView.Role => new AddRoleControl(),
                ControlView.Dashboard => new DashboardControl(),
                _ => new HomeControl(),
            };
        }

        if (status.ViewArea == 1)
            SideContent = page;
        else if (status.ViewArea == 0)
            MainContent = page;
    }

    // Self calling function
    private void OnStatusLogReceived(StatusLog message)
    {
        if (message is not null && !string.IsNullOrWhiteSpace(message.Message))
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                StatusMessage = message.Message;

                _statusClearTimer?.Stop();

                _statusClearTimer = new DispatcherTimer
                {
                    Interval = TimeSpan.FromSeconds(15)
                };

                _statusClearTimer.Tick += (s, e) =>
                {
                    StatusMessage = "Ready";
                    _statusClearTimer?.Stop();
                };

                _statusClearTimer.Start();
            });
        }
    }

    private async Task DashboardAsync()
    {
        try
        {
            IsBusy = true;
            StatusMessage = "Loading app...";

            await Application.Current.Dispatcher.InvokeAsync(() =>
            {
                SideContentTop = new DashboardControl();
                MainContent = new HomeControl();
                SideContent = new HomeControl();
            });

            StatusMessage = "Ready";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task HomeAsync()
    {
        try
        {
            IsBusy = true;
            StatusMessage = "Loading app...";

            await Application.Current.Dispatcher.InvokeAsync(() =>
            {
                SideContentTop = new DashboardControl();
                MainContent = new HomeControl();
                SideContent = new HomeControl();
            });

            StatusMessage = "Ready";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task UserAsync()
    {
        try
        {
            IsBusy = true;
            StatusMessage = "Loading User Info...";

            await Application.Current.Dispatcher.InvokeAsync(() =>
            {
                SideContent = new AddUserControl();
                MainContent = new UserListControl();
            });

            StatusMessage = "Ready";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task UserListAsync()
    {
        try
        {
            IsBusy = true;
            StatusMessage = "Loading User List...";

            await Application.Current.Dispatcher.InvokeAsync(() =>
            {
                MainContent = new UserListControl();
            });

            Messenger.Instance.Publish(new ContentWidowSize(AvailableWidth, AvailableHeight));

            StatusMessage = "Ready";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task RoleAsync()
    {
        try
        {
            IsBusy = true;
            StatusMessage = "Loading Role Info...";

            await Application.Current.Dispatcher.InvokeAsync(() =>
            {
                SideContent = new AddRoleControl();
                MainContent = new RoleListControl();
            });

            StatusMessage = "Ready";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task RoleListAsync()
    {
        try
        {
            IsBusy = true;
            StatusMessage = "Loading Role List...";

            await Application.Current.Dispatcher.InvokeAsync(() =>
            {
                MainContent = new RoleListControl();
            });

            Messenger.Instance.Publish(new ContentWidowSize(AvailableWidth, AvailableHeight));

            StatusMessage = "Ready";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    public void UpdateAvailableSize(double width, double height)
    {
        AvailableWidth = width;
        AvailableHeight = height;
    }

    public void Dispose()
    {
        Messenger.Instance.Unsubscribe<StatusLog>(OnStatusLogReceived);
        Messenger.Instance.Unsubscribe<ShowControl>(OnShowHideContentReceived);
        Messenger.Instance.Unsubscribe<StatusRecord>(OnTotalRecordReceived);


        GC.SuppressFinalize(this);
    }
}
