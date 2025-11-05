using ThermoSense.Commands;

using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;
using ThermoSense.Services.DbService;
using ThermoSense.Notifications;
using ThermoSense.Models;
using ThermoSense.Services.Notifications;

namespace ThermoSense.ViewModels.Roles;

public class AddRoleViewModel : BaseViewModel, IDisposable
{
    private readonly IDbService _db;

    public RelayCommand SaveCommand { get; }
    public RelayCommand CancelCommand { get; }


    public AddRoleViewModel(IDbService db)
    {
        _db = db;

        SaveCommand = new RelayCommand(SaveAsync, CanSave);
        CancelCommand = new RelayCommand(CancelAsync);

        Messenger.Instance.Subscribe<ItemSelectedMessage<Role>>(OnRoleSelected);

        _ = ResetFormAsync();
    }

    private Role? _currentRole;
    public Role? CurrentRole
    {
        get => _currentRole;
        set => SetProperty(ref _currentRole, value, onChanged: OnCurrentRoleChanged);
    }

    private string _name = string.Empty;
    [Required, StringLength(100, MinimumLength = 3)]
    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value, onChanged: () => Validate(value));
    }

    private string? _description;
    [StringLength(255)]
    public string? Description
    {
        get => _description;
        set => SetProperty(ref _description, value, onChanged: () => Validate(value));
    }

    private void Validate(object? value, [CallerMemberName] string propertyName = "")
    {
        ValidateProperty(value, propertyName);
        SaveCommand.RaiseCanExecuteChanged();
    }

    private async Task ResetFormAsync()
    {
        Name = string.Empty;
        Description = string.Empty;
        CurrentRole = null;

        ClearAllErrors();
        SaveCommand.RaiseCanExecuteChanged();

        await Task.CompletedTask;
    }

    private void OnRoleSelected(ItemSelectedMessage<Role> role)
    {
        // set Current role to the edit on form
        if (role.Item != null)
        {
            CurrentRole = role.Item;
        }
    }

    private async void OnCurrentRoleChanged()
    {
        ClearAllErrors();

        if (CurrentRole != null)
        {
            Name = CurrentRole.Name;
            Description = CurrentRole.Description;
        }

        SaveCommand.RaiseCanExecuteChanged();
        await Task.CompletedTask;
    }

    private bool CanSave()
    {
        bool requiredFieldsFilled = !string.IsNullOrWhiteSpace(Name);

        bool noValidationErrors = !GetAllErrors().Cast<string>().Any();

        if (!requiredFieldsFilled || !noValidationErrors)
        {
            return false;
        }

        return true;
    }

    private async Task<bool> IsUniqueRole(string roleName)
    {
        var role = await _db.Of<Role>().FindAsync(r => r.Name.ToLower().Equals(roleName.ToLower()));

        if (role == null)
        {
            return true;
        }

        return false;
    }

    private async Task SaveAsync()
    {
        bool isNew = CurrentRole == null || CurrentRole.Id == 0;

        string trimmedName = Name.Trim();
        string trimmedDescription = Description?.Trim() ?? string.Empty;

        if (isNew)
        {
            if (!await IsUniqueRole(trimmedName))
            {
                AddError(nameof(Name), "Role already exist.");
                return;
            }

            var newRole = new Role
            {
                Name = trimmedName,
                Description = trimmedDescription
            };

            await _db.Of<Role>().AddAsync(newRole);
            await _db.SaveChangesAsync();

            // Notify that a new role has been saved
            Messenger.Instance.Publish(new ItemSavedMessage());
            NotificationService.Notify($"Role {newRole.Name} has been created!");
        }
        else
        {
            var roleToUpdate = await _db.Of<Role>().FindAsync(r => r.Id == CurrentRole!.Id);
            if (roleToUpdate == null)
            {
                AddError(string.Empty, "Role not found.");
                return;
            }

            if (!(roleToUpdate.Name.ToLower() == trimmedName.ToLower()) && !await IsUniqueRole(trimmedName))
            {
                AddError(nameof(Name), "Role already exist.");
                return;
            }

            roleToUpdate.Name = Name.Trim();
            
            if (roleToUpdate.Description != trimmedDescription)
                roleToUpdate.Description = trimmedDescription;

            await _db.Of<Role>().UpdateAsync(roleToUpdate);
            await _db.SaveChangesAsync();

            // Notify that an existing user has been updated
            Messenger.Instance.Publish(new ItemUpdatedMessage());

            NotificationService.Notify($"Role {roleToUpdate.Name} has been updated!");
        }

        await ResetFormAsync();
    }

    private async Task CancelAsync()
    {
        NotificationService.Notify($"Role {CurrentRole?.Name} edit has been canceled!");
        await ResetFormAsync();

        Messenger.Instance.Publish(new ItemSelectedMessage<Role>(null));
    }

    public void Dispose()
    {
        Messenger.Instance.Unsubscribe<ItemSelectedMessage<Role>>(OnRoleSelected);
        GC.SuppressFinalize(this);
    }
}
