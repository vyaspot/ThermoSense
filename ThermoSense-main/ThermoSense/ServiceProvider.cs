using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

using ThermoSense.Data;
using ThermoSense.Services;
using ThermoSense.Services.DbService;
using ThermoSense.ViewModels.Home;
using ThermoSense.ViewModels.Login;
using ThermoSense.ViewModels.Main;
using ThermoSense.ViewModels.Roles;
using ThermoSense.ViewModels.Users;
using ThermoSense.Views.Login;
using ThermoSense.Views.Main;

namespace ThermoSense;

public static class ServiceProvider
{
    public static IServiceCollection AddAppLogging(this IServiceCollection services)
    {
        services.AddLogging(builder =>
        {
            builder.ClearProviders()
                    .AddConsole()
                    .AddDebug()
                    .AddEventLog()
                    .SetMinimumLevel(LogLevel.Information);
        });

        services.Configure<LoggerFilterOptions>(options =>
        {
            options.AddFilter("Microsoft.EntityFrameworkCore", LogLevel.Warning)
                    .AddFilter("System.Net.Http.HttpClient", LogLevel.Warning)
                    .MinLevel = LogLevel.Information;
        });

        return services;
    }

    public static IServiceCollection AddAppDatabase(this IServiceCollection services, IConfiguration config)
    {
        var connectionString = config.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Missing connection string: DefaultConnection");

        services.AddDbContext<SensorDbContext>(option =>
        {
            option.UseSqlite(connectionString)
                    .EnableSensitiveDataLogging(false)
                    .EnableDetailedErrors(true);
        });

        services.AddTransient<DataSeeder>();
        return services;
    }

    public static async Task InitializeDatabaseAsync(this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var sp = scope.ServiceProvider;

        var db = sp.GetRequiredService<SensorDbContext>();
        var logger = sp.GetRequiredService<ILogger<DataSeeder>>();
        var seeder = sp.GetRequiredService<DataSeeder>();

        try
        {
            logger.LogInformation("Starting database initialization...");

            if ((await db.Database.GetPendingMigrationsAsync()).Any())
            {
                logger.LogInformation("Applying pending migrations...");
                await db.Database.MigrateAsync();
            }
            else
            {
                logger.LogInformation("Database already up to date.");
            }

            await seeder.SeedAsync();
            logger.LogInformation("Database seeding complete.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Database initialization failed.");
            throw;
        }
    }

    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // Domain services
        services.AddTransient<IDbService, DbService>();

        services.AddScoped<IUserService, UserService>();

        services.AddTransient<IDialogService, DialogService>();



        return services;
    }

    public static IServiceCollection AddViewModels(this IServiceCollection services)
    {
        services.AddTransient<LoginViewModel>()
                .AddTransient<MainViewModel>()
                .AddTransient<HomeViewModel>()
                .AddTransient<RoleListViewModel>()
                .AddTransient<AddRoleViewModel>()
                .AddTransient<UserListViewModel>();

        services.AddScoped<AddUserViewModel>();


        return services;
    }

    public static IServiceCollection AddViews(this IServiceCollection services)
    {
        services.AddTransient<LoginWindow>();
        services.AddTransient<MainWindow>();
        return services;
    }
}
