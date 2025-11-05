using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

using System.IO;
using System.Windows;

using ThermoSense.Views.Login;


namespace ThermoSense;

public partial class App : Application
{
    private IHost? _host;
    private ILogger<App>? _logger;

    public static IServiceProvider Services =>
        ((App)Current)._host?.Services
        ?? throw new InvalidOperationException("Service provider not initialized.");

    protected override async void OnStartup(StartupEventArgs e)
    {
        try
        {
            _host = Host.CreateDefaultBuilder(e.Args)
                .ConfigureAppConfiguration(config =>
                {
                    config.SetBasePath(Directory.GetCurrentDirectory())
                          .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
                })
                .ConfigureServices((context, services) =>
                {
                    services
                        .AddAppLogging()
                        .AddAppDatabase(context.Configuration)
                        .AddApplicationServices()
                        .AddViewModels()
                        .AddViews();
                })
                .Build();

            _logger = _host.Services.GetRequiredService<ILogger<App>>();
            _logger.LogInformation("Application startup initiated.");

            await _host.Services.InitializeDatabaseAsync();

            var loginWindow = _host.Services.GetRequiredService<LoginWindow>();
            loginWindow.Show();

            _logger.LogInformation("Application started successfully.");
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Startup failed: {ex.Message}", "Fatal Error", MessageBoxButton.OK, MessageBoxImage.Error);
            _logger?.LogCritical(ex, "Unhandled startup exception.");
            Shutdown(-1);
        }

        base.OnStartup(e);
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _logger?.LogInformation("Shutting down application...");

        if (_host != null)
        {
            try
            {
                _host.StopAsync(TimeSpan.FromSeconds(3)).GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error while stopping host.");
            }
            finally
            {
                _host.Dispose();
                _host = null;
            }
        }

        _logger?.LogInformation("Goodbye!");
        base.OnExit(e);
    }
}
