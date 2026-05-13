using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MotionControlApp.Infrastructure.DependencyInjection;
using Serilog;
using System.Configuration;
using System.Data;
using System.Windows;

namespace MotionControlApp
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static IHost HostApp { get; private set; } = null!;

        public App()
        {
            HostApp = Host.CreateDefaultBuilder()
                .UseSerilog((context, services, loggerConfiguration) =>
                {
                    loggerConfiguration
                        .ReadFrom.Configuration(context.Configuration)
                        .ReadFrom.Services(services)
                        .Enrich.FromLogContext();
                })
                .ConfigureServices((context, services) =>
                {
                    services.AddApplicationServices();
                })
                .Build();
        }

        protected override async void OnStartup(StartupEventArgs e)
        {
            try
            {
                await HostApp.StartAsync();

                var mainWindow = HostApp.Services.GetRequiredService<MainWindow>();
                mainWindow.Show();

                base.OnStartup(e);
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "Application startup failed");
                throw;
            }
        }

        protected override async void OnExit(ExitEventArgs e)
        {
            try
            {
                await HostApp.StopAsync();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Application shutdown failed");
            }
            finally
            {
                Log.CloseAndFlush();
                HostApp.Dispose();
                base.OnExit(e);
            }
        }
    }

}
