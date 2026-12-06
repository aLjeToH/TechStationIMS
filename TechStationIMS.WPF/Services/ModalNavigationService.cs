using System.Windows;
using TechStationIMS.WPF.Core;
using TechStationIMS.WPF.MVVM.View.Windows;
using TechStationIMS.WPF.MVVM.ViewModel.Modal;
using TechStationIMS.WPF.View.Windows;

namespace TechStationIMS.WPF.Services
{
    public interface IModalNavigationService
    {
        event EventHandler ModalClosed;
        event EventHandler ModalOpened;
        void ShowModal<TViewModel>(int height, int width) where TViewModel : ViewModel;
        void ShowModal(int height, int width, ViewModel viewModel);
        void CloseModal();
        void ShowMessage<TViewModel>(int height, int width, string message) where TViewModel : ViewModel;
        void ShowMessageForLogin<TViewModel>(int height, int width, string message) where TViewModel : ViewModel;
        void ShowMessageForMainWindow<TViewModel>(int height, int width, string message) where TViewModel : ViewModel;
        void CloseMessage();
    }

    public class ModalNavigationService : IModalNavigationService
    {
        public event EventHandler ModalClosed;
        public event EventHandler ModalOpened;
        private readonly Func<Type, ViewModel> _viewModelFactory;
        private Window? _currentModalWindow; // Link on current modal window
        private Window? _currentMessageWindow; // Link on current message window

        public ModalNavigationService(Func<Type, ViewModel> viewModelFactory)
        {
            _viewModelFactory = viewModelFactory;
        }

        // Show modal
        public void ShowModal<TViewModel>(int height, int width) where TViewModel : ViewModel
        {
            // Create ViewModel
            var viewModel = _viewModelFactory.Invoke(typeof(TViewModel));

            // Link to MainWindow
            //var mainWindow = Application.Current.MainWindow as MainWindow;
            var mainWindow = Application.Current.Windows.OfType<MainWindow>().FirstOrDefault();

            // Show overlay
            mainWindow?.ShowOverlay();

            try
            {
                // Properties for ModalWindow
                var modalWindow = new ModalWindow
                {
                    Height = height,
                    Width = width,
                    Content = viewModel,
                    DataContext = viewModel,
                    Owner = mainWindow,
                    WindowStartupLocation = WindowStartupLocation.CenterOwner
                };

                ModalOpened?.Invoke(this, EventArgs.Empty);
                _currentModalWindow = modalWindow; // Save link on current modal window
                modalWindow.ShowDialog();
            }
            finally
            {
                // Hide overlay
                mainWindow?.HideOverlay();
            }
        }

        // Show modal with view model parameters
        public void ShowModal(int height, int width, ViewModel viewModel)
        {
            // Link to MainWindow
            //var mainWindow = Application.Current.MainWindow as MainWindow;
            var mainWindow = Application.Current.Windows.OfType<MainWindow>().FirstOrDefault();

            // Show overlay
            mainWindow?.ShowOverlay();

            try
            {
                // Properties for ModalWindow
                var modalWindow = new ModalWindow
                {
                    Height = height,
                    Width = width,
                    Content = viewModel,
                    DataContext = viewModel,
                    Owner = mainWindow,
                    WindowStartupLocation = WindowStartupLocation.CenterOwner
                };

                ModalOpened?.Invoke(this, EventArgs.Empty);
                _currentModalWindow = modalWindow; // Save link on current modal window
                modalWindow.ShowDialog();
            }
            finally
            {
                // Hide overlay
                mainWindow?.HideOverlay();
            }
        }

        public void CloseModal()
        {
            if (_currentModalWindow != null)
            {
                _currentModalWindow.Close();
                _currentModalWindow = null;

                ModalClosed?.Invoke(this, EventArgs.Empty);
            }
        }

        // Show success or error message
        public void ShowMessage<TViewModel>(int height, int width, string message) where TViewModel : ViewModel
        {
            // Create ViewModel
            var viewModel = _viewModelFactory.Invoke(typeof(TViewModel));

            if (viewModel is SuccessMessageViewModel successMessageViewModel)
                successMessageViewModel.Message = message;
            else if (viewModel is ErrorMessageViewModel errorMessageViewModel)
                errorMessageViewModel.Message = message;

            // Link to MainWindow
            //var mainWindow = Application.Current.MainWindow as MainWindow;
            var mainWindow = Application.Current.Windows.OfType<MainWindow>().FirstOrDefault();

            bool isOverlayVisible = mainWindow?.IsOverlayVisible() ?? false;

            try
            {
                // If overlay is not visible, show it. It is necessary to avoid conflict between the modal window and the message
                if (!isOverlayVisible)
                {
                    mainWindow?.ShowOverlay();
                }

                // Properties for MessageWindow
                var messageWindow = new MVVM.View.Windows.MessageWindow
                {
                    Height = height,
                    Width = width,
                    Content = viewModel,
                    DataContext = viewModel,
                    Owner = mainWindow,
                    WindowStartupLocation = WindowStartupLocation.CenterOwner
                };

                _currentMessageWindow = messageWindow;

                messageWindow.ShowDialog();
            }
            finally
            {
                // Hide overlay after message window is closed, if we showed it. It is necessary to avoid conflict between the modal window and the message
                if (!isOverlayVisible)
                {
                    mainWindow?.HideOverlay();
                }
            }
        }
        // Show success or error message for login
        public void ShowMessageForLogin<TViewModel>(int height, int width, string message) where TViewModel : ViewModel
        {
            // Create ViewModel
            var viewModel = _viewModelFactory.Invoke(typeof(TViewModel));

            if (viewModel is SuccessMessageViewModel successMessageViewModel)
                successMessageViewModel.Message = message;
            else if (viewModel is ErrorMessageViewModel errorMessageViewModel)
                errorMessageViewModel.Message = message;

            // Link to LoginWindow
            var loginWindow = Application.Current.MainWindow as LoginWindow;

            bool isOverlayVisible = loginWindow?.IsOverlayVisible() ?? false;

            try
            {
                // If overlay is not visible, show it. It is necessary to avoid conflict between the modal window and the message
                if (!isOverlayVisible)
                {
                    loginWindow?.ShowOverlay();
                }

                // Properties for MessageWindow
                var messageWindow = new MVVM.View.Windows.MessageWindow
                {
                    Height = height,
                    Width = width,
                    Content = viewModel,
                    DataContext = viewModel,
                    Owner = loginWindow,
                    WindowStartupLocation = WindowStartupLocation.CenterOwner
                };

                _currentMessageWindow = messageWindow;

                messageWindow.ShowDialog();
            }
            finally
            {
                // Hide overlay after message window is closed, if we showed it. It is necessary to avoid conflict between the modal window and the message
                if (!isOverlayVisible)
                {
                    loginWindow?.HideOverlay();
                }
            }
        }
        // Show success or error message for MainWindow
        public void ShowMessageForMainWindow<TViewModel>(int height, int width, string message) where TViewModel : ViewModel
        {
            // Create ViewModel
            var viewModel = _viewModelFactory.Invoke(typeof(TViewModel));

            if (viewModel is SuccessMessageViewModel successMessageViewModel)
                successMessageViewModel.Message = message;
            else if (viewModel is ErrorMessageViewModel errorMessageViewModel)
                errorMessageViewModel.Message = message;

            // Link to MainWindow
            var loginWindow = Application.Current.MainWindow as MainWindow;

            bool isOverlayVisible = loginWindow?.IsOverlayVisible() ?? false;

            try
            {
                // If overlay is not visible, show it. It is necessary to avoid conflict between the modal window and the message
                if (!isOverlayVisible)
                {
                    loginWindow?.ShowOverlay();
                }

                // Properties for MessageWindow
                var messageWindow = new MVVM.View.Windows.MessageWindow
                {
                    Height = height,
                    Width = width,
                    Content = viewModel,
                    DataContext = viewModel,
                    Owner = loginWindow,
                    WindowStartupLocation = WindowStartupLocation.CenterOwner
                };

                _currentMessageWindow = messageWindow;

                messageWindow.ShowDialog();
            }
            finally
            {
                // Hide overlay after message window is closed, if we showed it. It is necessary to avoid conflict between the modal window and the message
                if (!isOverlayVisible)
                {
                    loginWindow?.HideOverlay();
                }
            }
        }

        public void CloseMessage()
        {
            if (_currentMessageWindow != null)
            {
                _currentMessageWindow.Close();
                _currentMessageWindow = null;
            }
        }
    }
}
