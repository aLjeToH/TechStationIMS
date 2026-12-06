using TechStationIMS.WPF.Core;
using TechStationIMS.WPF.MVVM.ViewModel.Home;
using TechStationIMS.WPF.MVVM.ViewModel.Invoices;
using TechStationIMS.WPF.MVVM.ViewModel.Modal;
using TechStationIMS.WPF.MVVM.ViewModel.Parts;
using TechStationIMS.WPF.MVVM.ViewModel.Reports;
using TechStationIMS.WPF.MVVM.ViewModel.Reservation;
using TechStationIMS.WPF.MVVM.ViewModel.Warehouse;
using TechStationIMS.WPF.Services;

namespace TechStationIMS.WPF.MVVM.ViewModel
{
    public class MainViewModel : Core.ViewModel
    {
        private IMenuNavigationService _navigation;
        public IMenuNavigationService Navigation
        {
            get => _navigation;
            set
            {
                _navigation = value;
                OnPropertyChanged();
            }
        }
        private readonly INavigationService _navigationService;
        private readonly IModalNavigationService _modalNavigationService;
        private string _currentButton;
        private string _currentUser;
        private bool _isInvoiceButtonVisible;
        private bool _isReservationButtonVisible;
        private bool _isReportButtonVisible;
        private bool _isWarehouseButtonVisible;
        public bool IsInvoiceButtonVisible
        {
            get => _isInvoiceButtonVisible;
            set
            {
                _isInvoiceButtonVisible = value;
                OnPropertyChanged(nameof(IsInvoiceButtonVisible));
            }
        }
        public bool IsReservationButtonVisible
        {
            get => _isReservationButtonVisible;
            set
            {
                _isReservationButtonVisible = value;
                OnPropertyChanged(nameof(IsReservationButtonVisible));
            }
        }
        public bool IsReportButtonVisible
        {
            get => _isReportButtonVisible;
            set
            {
                _isReportButtonVisible = value;
                OnPropertyChanged(nameof(IsReportButtonVisible));
            }
        }
        public bool IsWarehouseButtonVisible
        {
            get => _isWarehouseButtonVisible;
            set
            {
                _isWarehouseButtonVisible = value;
                OnPropertyChanged(nameof(IsWarehouseButtonVisible));
            }
        }
        public string CurrentButton
        {
            get => _currentButton;
            set
            {
                _currentButton = value;
                OnPropertyChanged(nameof(CurrentButton));
                NavigateToView(_currentButton);
            }
        }
        public string CurrentUser
        {
            get => _currentUser;
            set
            {
                _currentUser = value;
                OnPropertyChanged(nameof(CurrentUser));
            }
        }

        // Navigation commands
        public RelayCommand NavigateToHomeCommand { get; set; }
        public RelayCommand NavigateToPartsTableCommand { get; set; }
        public RelayCommand NavigateToWarehouseCommand { get; set; }
        public RelayCommand NavigateToReservationCommand { get; set; }
        public RelayCommand NavigateToInvoicesCommand { get; set; }
        public RelayCommand NavigateToReportsCommand { get; set; }
        public RelayCommand ExitApplicationCommand { get; set; }
        public RelayCommand BackToAuthorizarionCommand { get; set; }

        public MainViewModel(IMenuNavigationService menuNavigationService,
                             INavigationService navigationService,
                             IModalNavigationService modalNavigationService)
        {
            _navigation = menuNavigationService;
            _navigationService = navigationService;
            _modalNavigationService = modalNavigationService;

            // Navigation commands
            NavigateToHomeCommand = new RelayCommand(o => CurrentButton = "Home", o => true);
            NavigateToPartsTableCommand = new RelayCommand(o => CurrentButton = "Parts", o => true);
            NavigateToWarehouseCommand = new RelayCommand(o => CurrentButton = "Warehouse", o => true);
            NavigateToReservationCommand = new RelayCommand(o => CurrentButton = "Reservation", o => true);
            NavigateToInvoicesCommand = new RelayCommand(o => CurrentButton = "Invoices", o => true);
            NavigateToReportsCommand = new RelayCommand(o => CurrentButton = "Reports", o => true);
            ExitApplicationCommand = new RelayCommand(o => ExitApplication(), o => true);
            BackToAuthorizarionCommand = new RelayCommand(o => BackToAuthorizarion(), o => true);

            Mediator.Instance.UserAuthenticated += OnUserAuthenticated;
            Mediator.Instance.MenuButtonChanged += OnButtonChanged;

            // Startup view
            CurrentButton = "Parts";
        }

        private void NavigateToView(string tabName)
        {
            switch (tabName)
            {
                case "Home":
                    _navigation.NavigateTo<HomeViewModel>();
                    break;
                case "Parts":
                    _navigation.NavigateTo<PartsInfoViewModel>();
                    break;
                case "Warehouse":
                    _navigation.NavigateTo<WarehouseInfoViewModel>();
                    break;
                case "Reservation":
                    _navigation.NavigateTo<PartsReservationInfoViewModel>();
                    break;
                case "Invoices":
                    _navigation.NavigateTo<InvoicesInfoViewModel>();
                    break;
                case "Reports":
                    _navigation.NavigateTo<ReportsViewModel>();
                    break;
            }
        }

        private void BackToAuthorizarion()
        {
            var ExitUserViewModel = new ExitFromUserViewModel(_modalNavigationService, _navigationService)
            {
                Message = $"Ви впевнені, що хочете вийти з облікового запису '{CurrentUser}'?"
            };

            _modalNavigationService.ShowModal(220, 360, ExitUserViewModel);
        }

        private void OnButtonChanged(string button)
        {
            CurrentButton = button;
        }

        private void ExitApplication()
        {
            var ExitViewModel = new ExitFromApplicationViewModel(_modalNavigationService);

            _modalNavigationService.ShowModal(220, 320, ExitViewModel);
        }

        private void OnUserAuthenticated(string login)
        {
            if (login == "mechanic")
            {
                CurrentUser = "Механік";
                IsReportButtonVisible = false;
                IsReservationButtonVisible = true;
                IsInvoiceButtonVisible = false;
            }
            if (login == "operator")
            {
                CurrentUser = "Оператор";
                IsReportButtonVisible = false;
                IsReservationButtonVisible = true;
                IsInvoiceButtonVisible = true;
            }
            if (login == "manager")
            {
                CurrentUser = "Менеджер";
                IsReservationButtonVisible = false;
                IsInvoiceButtonVisible = true;
                IsReportButtonVisible = true;
            }
            if (login == "admin")
            {
                CurrentUser = "Адміністратор";
                IsReservationButtonVisible = true;
                IsInvoiceButtonVisible = true;
                IsReportButtonVisible = true;
            }
        }
    }
}
