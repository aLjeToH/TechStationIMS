using System.Windows;
using TechStationIMS.WPF.Core;
using TechStationIMS.WPF.MVVM.View.Windows;
using TechStationIMS.WPF.Services;
using TechStationIMS.WPF.View.Windows;

namespace TechStationIMS.WPF.MVVM.ViewModel.Modal
{
    public class ExitFromUserViewModel : Core.ViewModel
    {
        private readonly IModalNavigationService _modalNavigationService;
        private readonly INavigationService _navigationService;
        private string _message;
        public string Message
        {
            get => _message;
            set
            {
                _message = value;
                OnPropertyChanged(Message);
            }
        }
        public RelayCommand ExitFromUserCommand { get; set; }
        public RelayCommand CancelExitFromUserCommand { get; set; }

        public ExitFromUserViewModel(IModalNavigationService modalNavigationService,
                                     INavigationService navigationService)
        {
            _modalNavigationService = modalNavigationService;
            _navigationService = navigationService;

            ExitFromUserCommand = new RelayCommand(o => ExitFromUser(), o => true);
            CancelExitFromUserCommand = new RelayCommand(o => CloseModal(), o => true);
        }

        private void ExitFromUser()
        {
            Mediator.Instance.NotifyUserAuthenticated(string.Empty);
            _modalNavigationService.CloseModal();

            Application.Current.Windows.OfType<MainWindow>().FirstOrDefault()?.Hide();
            _navigationService.ShowLoginWindow();

            Mediator.Instance.ChangeMenuButtonsAfterExit("WarehouseStockTable", "Reserved", "InvoicesTable", "Parts");
            Mediator.Instance.ChangeMenuButton("Parts");
        }

        private void CloseModal()
        {
            _modalNavigationService.CloseModal();
        }
    }
}
