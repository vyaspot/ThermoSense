using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

using ThermoSense.Commands;
using ThermoSense.Extensions;
using ThermoSense.Models;
using ThermoSense.Notifications;
using ThermoSense.Services;
using ThermoSense.Services.DbService;
using ThermoSense.Services.Notifications;
using ThermoSense.Validations;

namespace ThermoSense.ViewModels.Users;

public class AddUserViewModel : BaseViewModel, IDisposable
{
    private readonly IDbService _db;
    private readonly IUserService _userService;

    public RelayCommand SaveCommand { get; }
    public RelayCommand CancelCommand { get; }

    public AddUserViewModel(IDbService db, IUserService userService)
    {
        _db = db;
        _userService = userService;

        SaveCommand = new RelayCommand(SaveAsync, CanSave);
        CancelCommand = new RelayCommand(CancelAsync);

        Messenger.Instance.Subscribe<ItemSelectedMessage<User>>(OnUserSelected);

        _ = LoadRolesAsync();
        _ = ResetFormAsync();
    }

    private User? _currentUser;
    public User? CurrentUser
    {
        get => _currentUser;
        set => SetProperty(ref _currentUser, value, onChanged: () =>
        {
            OnPropertyChanged(nameof(PasswordPlaceholder));
            OnCurrentUserChanged();
        });
    }

    public string PasswordPlaceholder => CurrentUser == null ? "Enter Password..." : "Reset password...";

    private string _name = string.Empty;
    [Required, StringLength(100, MinimumLength = 3)]
    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value, onChanged: () => Validate(value));
    }

    private string _email = string.Empty;
    [Required, EmailAddress]
    public string Email
    {
        get => _email;
        set => SetProperty(ref _email, value, onChanged: () => Validate(value));
    }

    private string _password = string.Empty;
    [StringLength(50, MinimumLength = 8), PasswordComplexity]
    public string Password
    {
        get => _password;
        set => SetProperty(ref _password, value, onChanged: () => Validate(value));
    }

    private ObservableCollection<Role> _roles = [];
    public ObservableCollection<Role> Roles
    {
        get => _roles;
        set => SetProperty(ref _roles, value);
    }

    private Role _selectedRole = new();
    [CustomValidation(typeof(AddUserViewModel), nameof(ValidateSelectedRole))]
    public Role SelectedRole
    {
        get => _selectedRole;
        set => SetProperty(ref _selectedRole, value, onChanged: () => Validate(value));
    }

    private void Validate(object? value, [CallerMemberName] string propertyName = "")
    {
        ValidateProperty(value, propertyName);
        SaveCommand.RaiseCanExecuteChanged();
    }

    private async Task LoadRolesAsync()
    {
        List<Role> roles = [new() { Id = 0, Name = "-- Select Role --" }];
        var fetchedRoles = await _db.Of<Role>().GetAllAsync();
        if (fetchedRoles != null)
            roles.AddRange(fetchedRoles);

        Roles = new ObservableCollection<Role>(roles);
        _selectedRole = Roles.First();
    }

    private async Task ResetFormAsync()
    {
        Name = string.Empty;
        Email = string.Empty;
        Password = string.Empty;

        _selectedRole = Roles.First();
        _currentUser = null;

        ClearAllErrors();

        SaveCommand.RaiseCanExecuteChanged();
        CancelCommand.RaiseCanExecuteChanged();

        OnPropertyChanged(nameof(SelectedRole));
        OnPropertyChanged(nameof(CurrentUser));

        await Task.CompletedTask;
    }

    private void OnUserSelected(ItemSelectedMessage<User> selected)
    {
        // set Current selected to edit
        if (selected.Item != null)
        {
            CurrentUser = selected.Item;
        }
    }

    private void OnCurrentUserChanged()
    {
        ClearAllErrors();

        if (CurrentUser != null)
        {
            Name = CurrentUser.Name;
            Email = CurrentUser.Email;

            if (!Roles.Any())
                _ = LoadRolesAsync();

            SelectedRole = Roles.First(r => r.Id == CurrentUser.RoleId);
        }

        SaveCommand.RaiseCanExecuteChanged();
    }

    private bool CanSave()
    {
        bool requiredFields =
            !string.IsNullOrWhiteSpace(Name) &&
            !string.IsNullOrWhiteSpace(Email);

        bool passwordValid =
            CurrentUser != null || !string.IsNullOrWhiteSpace(Password);

        bool noValidationErrors = !GetAllErrors().Cast<string>().Any();

        if (requiredFields && passwordValid && noValidationErrors && SelectedRole.Id == 0)
        {
            requiredFields = false;
            SelectedRole = new();
        }

        if (requiredFields && passwordValid && noValidationErrors && CurrentUser == null)
        {
            if (!ValidateAllProperties())
            {
                if (CurrentUser != null && string.IsNullOrEmpty(Password))
                {
                    ClearErrors(nameof(Password));
                }
            }
        }

        return requiredFields && passwordValid && noValidationErrors;
    }

    private async Task SaveAsync()
    {
        bool isNew = CurrentUser == null || CurrentUser.Id == 0;

        string trimmedEmail = Email.Trim().ToLower();

        if (isNew)
        {
            if (!await _userService.IsUniqueEmail(trimmedEmail))
            {
                AddError(nameof(Email), "Email already registered.");
                return;
            }

            var newUser = new User
            {
                Name = Name.Trim(),
                Email = trimmedEmail,
                RoleId = SelectedRole.Id,
                PasswordHash = Password.ToHashPassword()
            };

            await _db.Of<User>().AddAsync(newUser);
            await _db.SaveChangesAsync();

            // Notify that a new selected has been saved
            Messenger.Instance.Publish(new ItemSavedMessage());

            NotificationService.Notify($"User {newUser.Name} has been created!");
        }
        else
        {
            var userToUpdate = await _db.Of<User>().FindAsync(u => u.Id == CurrentUser!.Id);
            if (userToUpdate == null)
            {
                AddError(string.Empty, "User not found.");
                return;
            }

            if (!(userToUpdate.Email == trimmedEmail) && !await _userService.IsUniqueEmail(trimmedEmail))
            {
                AddError(nameof(Email), "Email already registered.");
                return;
            }

            userToUpdate.Name = Name.Trim();
            userToUpdate.Email = trimmedEmail;
            userToUpdate.RoleId = SelectedRole.Id;
            userToUpdate.Role = SelectedRole;

            if (!string.IsNullOrWhiteSpace(Password))
                userToUpdate.PasswordHash = Password.ToHashPassword();

            await _db.Of<User>().UpdateAsync(userToUpdate);
            await _db.SaveChangesAsync();

            // Notify that an existing selected has been updated
            Messenger.Instance.Publish(new ItemUpdatedMessage());

            NotificationService.Notify($"User {userToUpdate.Name} has been updated!");
        }

        await ResetFormAsync();
    }

    private async Task CancelAsync()
    {
        await ResetFormAsync();

        Messenger.Instance.Publish(new ItemSelectedMessage<User>(null));
    }

    public static ValidationResult? ValidateSelectedRole(Role role, ValidationContext context)
    {
        if (role == null || role.Id == 0)
        {
            return new ValidationResult("Please select a valid role.", [nameof(SelectedRole)]);
        }

        ArgumentNullException.ThrowIfNull(context);
        return ValidationResult.Success;
    }

    public void Dispose()
    {
        Messenger.Instance.Unsubscribe<ItemSelectedMessage<User>>(OnUserSelected);
        GC.SuppressFinalize(this);
    }
}
