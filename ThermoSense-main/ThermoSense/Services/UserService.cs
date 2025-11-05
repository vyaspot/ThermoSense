using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

using ThermoSense.Extensions;
using ThermoSense.Models;
using ThermoSense.Services.DbService;

namespace ThermoSense.Services;

public class UserService(IDbService db, ILogger<UserService> logger) : IUserService
{
    private readonly IDbService _db = db;
    private readonly ILogger<UserService> _logger = logger;

    private User? CurrentUser { get; set; }

    public async Task<User?> GetUserByEmailAsync(string email)
        => await _db.Of<User>().FindAsync(x => x.Email == email);

    public async Task<User?> AuthenticateAsync(string email, string password)
    {
        try
        {
            var user = await _db.Of<User>()
                .AsQueryable()
                .Include(x => x.Role)
                .FirstOrDefaultAsync(u => u.Email == email);

            if (user == null)
            {
                _logger.LogInformation($"User '{user?.Email}' not found!");
                return null;
            }

            if (user.PasswordHash == password.ToHashPassword())
            {
                CurrentUser = user;

                _logger.LogInformation($"User '{user.Name}' login with '{user.Email}'.");

                return user;
            }

            _logger.LogInformation($"User '{user.Name}' login failed with '{user.Email}'.");

            return null;
        }
        catch (Exception)
        {
            _logger.LogCritical("Loginfaild");
            return null;
        }
    }

    public async Task ChangePasswordAsync(int userId, string currentPassword, string newPassword)
    {
        var user = await _db.Of<User>().FindAsync(u => u.Id == userId);
        if (user == null || user.PasswordHash != currentPassword.ToHashPassword())
        {
            throw new UnauthorizedAccessException("Current password is incorrect.");
        }

        user.PasswordHash = newPassword.ToHashPassword();

        await _db.SaveChangesAsync();
    }

    public async Task ResetPasswordAsync(string email, string newPassword)
    {
        var user = await _db.Of<User>().FindAsync(u => u.Email == email);
        if (user != null)
        {
            user.PasswordHash = newPassword.ToHashPassword();
            await _db.SaveChangesAsync();
        }
    }

    public string GetLoggedInUserName()
    {
        if (CurrentUser != null)
        {
            return !string.IsNullOrWhiteSpace(CurrentUser.Name)
                ? CurrentUser.Name
                : CurrentUser.Email;
        }

        return string.Empty;
    }

    public User? GetLoggedInUser()
    {
        return CurrentUser;
    }

    public async Task<bool> IsUniqueEmail(string email)
    {
        // email found in database : true
        // including soft deleted users
        var unique = await _db.Of<User>()
                              .AsQueryable()
                              .AsNoTracking()
                              .AnyAsync(x => x.Email.ToLower() == email.ToLower());

        return !unique; // return: false
    }

    public bool IsAdmin() => CurrentUser?.Role.Name.ToLower() == "admin";
}
