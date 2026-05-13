using Microsoft.Extensions.DependencyInjection;
using MotionControlApp.ViewModels;

namespace MotionControlApp.Infrastructure.DependencyInjection
{
    public static class ServiceRegistration
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddSingleton<MainWindow>();
            services.AddSingleton<MainWindowViewModel>();

            return services;
        }
    }
}
