using System.Linq.Expressions;

using ThermoSense.Enums;
using ThermoSense.Models;
using ThermoSense.Notifications;
using ThermoSense.Services;
using ThermoSense.Services.DbService;
using ThermoSense.Services.Notifications;

namespace ThermoSense.ViewModels.Users;

public class UserListViewModel : PagedItemViewModel<User>
{
    public UserListViewModel(IDbService db, IDialogService dialogService) : base(db, dialogService)
    {
        _ = LoadItemAsync();
    }

    protected override async Task<PagedList<User>> FetchItemAsync(string query)
    {
        query = query?.Trim().ToLower() ?? string.Empty;

        var userRepo = _db.Of<User>();
        int totalRows = userRepo.AsQueryable().Count();

        Expression<Func<User, bool>>? filter = null;

        if (!string.IsNullOrWhiteSpace(query))
        {
            filter = u => (u.Email != null && (u.Email.Contains(query) || u.Email == query)) ||
                (u.Name != null && (u.Name.ToLower().Contains(query) || u.Name.ToLower() == query));
        }

        var pagedResult = await userRepo
            .GetPagedAsync(
                CurrentPage,
                PageSize,
                filter,
                orderBy: q => q.OrderBy(u => u.Id)
            );

        int currentRows = pagedResult.TotalItemCount;

        Messenger.Instance.Publish(new StatusRecord(totalRows, currentRows));

        ControlName = ControlView.User;

        return pagedResult;
    }

    protected override async Task OnItemDeleted(User user)
    {
        if (user == null) return;

        await _db.Of<User>().DeleteAsync(user);
        await _db.SaveChangesAsync();

        NotificationService.Notify($"User {user.Name} has been deleted.");
    }

    protected override void OnItemEditing(User item)
    {
        NotificationService.Notify($"User {item.Name} is being edited.");
    }
}
