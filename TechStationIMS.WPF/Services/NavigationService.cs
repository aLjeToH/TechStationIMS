using Microsoft.Extensions.DependencyInjection;
using TechStationIMS.WPF.MVVM.View.Windows;
using TechStationIMS.WPF.View.Windows;

namespace TechStationIMS.WPF.Services
{
    public interface INavigationService
    {
        void ShowMainWindow();
        void ShowLoginWindow();
    }

    public class NavigationService : INavigationService
    {
        private readonly IServiceProvider _serviceProvider;

        public NavigationService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public void ShowMainWindow()
        {
            var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
            mainWindow.Show();
        }

        public void ShowLoginWindow()
        {
            var loginWindow = _serviceProvider.GetRequiredService<LoginWindow>();
            loginWindow.Show();
        }
    }
}
