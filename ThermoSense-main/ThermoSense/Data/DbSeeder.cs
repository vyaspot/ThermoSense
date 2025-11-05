using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Logging;

using ThermoSense.Extensions;
using ThermoSense.Models;
using ThermoSense.Services.DbService;

namespace ThermoSense.Data;

public class DataSeeder(
    ILogger<DataSeeder> logger,
    IDbService db)
{
    private readonly ILogger<DataSeeder> _logger = logger;
    private readonly IDbService _db = db;

    public async Task SeedAsync()
    {
        // ensure database is created, try to fetch roles
        int commit = 0;
        try
        {
            var roles = await _db.Of<Role>().GetAllAsync();
            var users = await _db.Of<User>().GetAllAsync();

            _logger.LogInformation("Seeding started...");

            if (!roles!.Any())
            {
                await SeedRolesAsync();
                commit = await _db.SaveChangesAsync();
            }

            if (!users!.Any())
            {
                await SeedUsersAsync();
                commit = await _db.SaveChangesAsync();
            }

            if (commit <= 0)
            {
                _logger.LogCritical("Database seeding faild!");
            }
            else
            {
                _logger.LogInformation("Database seeded.");
            }
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 1 && ex.Message.Contains("no such table"))
        {
            _logger.LogCritical("Database not found.");
            return;
        }
    }

    private async Task SeedRolesAsync()
    {
        var roles = new List<Role>
        {
            new() { Name = "Admin" },
            new() { Name = "User" },
        };

        await _db.Of<Role>().AddRangeAsync(roles);
    }

    private async Task SeedUsersAsync()
    {
        const string masterPassword = "Admin@123";
        var passwordHash = masterPassword.ToHashPassword();

        var adminRole = await _db.Of<Role>().FindAsync(r => r.Name == "Admin");
        var userRole = await _db.Of<Role>().FindAsync(r => r.Name == "User");

        if (adminRole is null || userRole is null)
        {
            _logger.LogError("Roles must be seeded before users.");
            throw new InvalidOperationException("Roles must be seeded before users.");
        }

        var users = new List<User>
        {
            new()
            {
                Name = "Administrator",
                Email = "admin@info.com",
                UserName = "admin@info.com",
                PasswordHash = passwordHash,
                Role = adminRole
            },
            new()
            {
                Name = "User",
                Email = "user@info.com",
                UserName = "user@info.com",
                PasswordHash = passwordHash,
                Role = userRole
            }
        };

        await _db.Of<User>().AddRangeAsync(users);
    }
}
