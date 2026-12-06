using System.Windows;
using System.Windows.Input;

namespace TechStationIMS.WPF.MVVM.View.Windows
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        public void ShowOverlay()
        {
            Overlay.Visibility = Visibility.Visible;
        }

        public void HideOverlay()
        {
            Overlay.Visibility = Visibility.Collapsed;
        }

        public bool IsOverlayVisible()
        {
            return Overlay.Visibility == Visibility.Visible;
        }

        private void Border_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
                DragMove();
        }

        private void ButtonMinimize_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.MainWindow = this;
            Application.Current.MainWindow.WindowState = WindowState.Minimized;
        }

        private void ButtonClose_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.MainWindow = this;
            Application.Current.Shutdown();
        }
    }
}
