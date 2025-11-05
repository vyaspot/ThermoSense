using ThermoSense.Models;

namespace ThermoSense.Services;

public interface IUserService
{
    Task<User?> GetUserByEmailAsync(string email);
    Task<User?> AuthenticateAsync(string email, string password);
    Task ChangePasswordAsync(int userId, string currentPassword, string newPassword);
    Task ResetPasswordAsync(string email, string newPassword);
    string GetLoggedInUserName();
    User? GetLoggedInUser();
    Task<bool> IsUniqueEmail(string email);
    bool IsAdmin();
}
