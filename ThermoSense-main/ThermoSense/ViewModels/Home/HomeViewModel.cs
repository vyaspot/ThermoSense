using ThermoSense.Services;

namespace ThermoSense.ViewModels.Home;

public class HomeViewModel : BaseViewModel
{
    private readonly IUserService _userService;

    public HomeViewModel(IUserService userService)
    {
        _userService = userService;

        LoadLoggedInUser();
    }

    private string? _loggedInUser;

    public string? LoggedInUser
    {
        get => _loggedInUser;
        set => SetProperty(ref _loggedInUser, value, onChanged: () => OnPropertyChanged());
    }

    private string? _role;

    public string? Role
    {
        get => _role;
        set => SetProperty(ref _role, value, onChanged: () => OnPropertyChanged());
    }


    private void LoadLoggedInUser()
    {
        var currentUser = _userService.GetLoggedInUser();

        if (currentUser != null)
        {
            LoggedInUser = $":  {currentUser.Name}";
            Role = $":  {currentUser.Role.Name}";
        }
    }
}
