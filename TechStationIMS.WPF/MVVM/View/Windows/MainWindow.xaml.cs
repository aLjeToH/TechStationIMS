using System.Windows;
using System.Windows.Input;
using TechStationIMS.WPF.Core;
using TechStationIMS.WPF.MVVM.ViewModel;

namespace TechStationIMS.WPF.View.Windows
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            this.StateChanged += MainWindow_StateChanged;
        }

        private void MainWindow_StateChanged(object? sender, EventArgs e)
        {
            if (this.WindowState == WindowState.Maximized)
            {
                ButtonMaximize.Visibility = Visibility.Collapsed;
                ButtonRestore.Visibility = Visibility.Visible;
            }
            else if (this.WindowState == WindowState.Normal)
            {
                ButtonMaximize.Visibility = Visibility.Visible;
                ButtonRestore.Visibility = Visibility.Collapsed;
            }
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
            //Application.Current.MainWindow = this;
            //Application.Current.MainWindow.WindowState = WindowState.Minimized;

            var mainWindow = Window.GetWindow(this);
            mainWindow.WindowState = WindowState.Minimized;
        }

        private void ButtonMaximize_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = Window.GetWindow(this);
            mainWindow.WindowState = WindowState.Maximized;

            //Application.Current.MainWindow = this;
            //Application.Current.MainWindow.WindowState = WindowState.Maximized;
            ButtonMaximize.Visibility = Visibility.Collapsed;
            ButtonRestore.Visibility = Visibility.Visible;
        }

        private void ButtonClose_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.MainWindow = this;
            Application.Current.Shutdown();
        }

        private void ButtonRestore_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = Window.GetWindow(this);
            mainWindow.WindowState = WindowState.Normal;

            //Application.Current.MainWindow = this;
            //Application.Current.MainWindow.WindowState = WindowState.Normal;
            ButtonRestore.Visibility = Visibility.Collapsed;
            ButtonMaximize.Visibility = Visibility.Visible;
        }
    }
}