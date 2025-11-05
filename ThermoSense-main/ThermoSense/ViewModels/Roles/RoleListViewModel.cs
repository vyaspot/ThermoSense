using Microsoft.EntityFrameworkCore;

using System.Linq.Expressions;

using ThermoSense.Enums;
using ThermoSense.Models;
using ThermoSense.Notifications;
using ThermoSense.Services;
using ThermoSense.Services.DbService;
using ThermoSense.Services.Notifications;
using ThermoSense.ViewModels.ReplaceDialog;
using ThermoSense.Views.ReplaceDialog;

namespace ThermoSense.ViewModels.Roles;

public class RoleListViewModel : PagedItemViewModel<Role>
{
    public RoleListViewModel(IDbService db, IDialogService dialogService)
        : base(db, dialogService)
    {
        _ = LoadItemAsync();
    }

    protected override async Task<PagedList<Role>> FetchItemAsync(string query)
    {
        query = query?.Trim().ToLower() ?? string.Empty;

        var roleRepo = _db.Of<Role>();
        int totalRows = roleRepo.AsQueryable().Count();

        Expression<Func<Role, bool>>? filter = null;

        if (!string.IsNullOrWhiteSpace(query))
        {
            filter = u => !string.IsNullOrWhiteSpace(u.Name) &&
                u.Name.ToLower().Contains(query) ||
                u.Name.ToLower() == query;
        }

        var pagedResult = await roleRepo
            .GetPagedAsync(
                CurrentPage,
                PageSize,
                filter,
                orderBy: q => q.OrderBy(r => r.Id)
            );

        int currentRows = pagedResult.TotalItemCount;

        Messenger.Instance.Publish(new StatusRecord(totalRows, currentRows));

        ControlName = ControlView.Role;

        return pagedResult;
    }

    protected override async Task OnItemDeleted(Role role)
    {
        if (role == null) return;

        var usersToUpdate = await _db.Of<User>().AsQueryable()
            .Where(u => u.RoleId == role.Id)
            .ToListAsync();

        if (!usersToUpdate.Any())
        {
            bool confirm = _dialogService.ShowConfirmDelete(
                $"Are you sure you want to delete the role '{role.Name}'?",
                "Delete Role"
            );

            if (confirm)
            {
                await _db.Of<Role>().DeleteAsync(role);
                await _db.SaveChangesAsync();

                NotificationService.Notify($"Role '{role.Name}' has been deleted.");
            }
            return;
        }

        var roles = new List<Role>
        {
            new() { Id = 0, Name = $"-- Choose one to replace --" }
        };

        var fetchedRoles = await _db.Of<Role>().GetAllAsync() ?? [];
        roles.AddRange(fetchedRoles.Where(r => r.Id != role.Id));

        if (roles.Count <= 1) // only dummy option remains
        {
            NotificationService.Notify($"Deletion of role '{role.Name}' cancelled. No other roles available for reassignment.");
            return;
        }

        var vm = new ReplaceDialogViewModel<Role>(roles, nameof(Role.Name))
        {
            SelectedReplacement = roles.First(),
            EntityName = role.Name,
        };

        var dialogWindow = new ReplaceDialogWindow(vm)
        {
            Owner = App.Current.MainWindow,
        };

        if (dialogWindow.ShowDialog() == true)
        {
            if (vm.SelectedReplacement == null || vm.SelectedReplacement.Id == 0)
            {
                _dialogService.ShowWarning($"Deletion cancelled. You must select a valid replacement role for '{role.Name}'.");
                NotificationService.Notify($"Deletion of role '{role.Name}' cancelled. No valid replacement selected.");

                return;
            }

            try
            {
                foreach (var user in usersToUpdate)
                {
                    user.RoleId = vm.SelectedReplacement.Id;
                    await _db.Of<User>().UpdateAsync(user);
                }

                await _db.Of<Role>().DeleteAsync(role);

                NotificationService.Notify($"Role '{role.Name}' has been deleted and replaced by '{vm.SelectedReplacement.Name}'.");
            }
            catch (Exception ex)
            {
                NotificationService.Notify($"Error deleting role '{role.Name}': {ex.Message}");
                _dialogService.ShowInfo("An error occurred while deleting the role. Changes were rolled back.");
                return;
            }

            await _db.SaveChangesAsync();
        }
    }


    protected override void OnItemEditing(Role role)
    {
        NotificationService.Notify($"Patient {role.Name} is being edited.");
    }
}
