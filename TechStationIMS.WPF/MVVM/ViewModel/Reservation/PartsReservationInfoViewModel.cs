using TechStationIMS.WPF.Core;
using TechStationIMS.WPF.Services;

namespace TechStationIMS.WPF.MVVM.ViewModel.Reservation
{
    public class PartsReservationInfoViewModel : Core.ViewModel
    {
        private ITableNavigationService _tableNavigation;
        public ITableNavigationService TableNavigation
        {
            get => _tableNavigation;
            set
            {
                _tableNavigation = value;
                OnPropertyChanged();
            }
        }
        private string _currentTab;
        public string CurrentTab
        {
            get => _currentTab;
            set
            {
                _currentTab = value;
                OnPropertyChanged(nameof(CurrentTab));
                NavigateToTable(_currentTab);
            }
        }

        // Commands to open the Tables
        public RelayCommand SelectReservedTabCommand { get; }
        public RelayCommand SelectAwaitingIssuanceTabCommand { get; }
        public RelayCommand SelectIssuedTabCommand { get; }
        public RelayCommand SelectCancelledTabCommand { get; }

        public PartsReservationInfoViewModel(ITableNavigationService tableNavigation)
        {
            _tableNavigation = tableNavigation;

            // Commands to open the Tables
            SelectReservedTabCommand = new RelayCommand(o => CurrentTab = "Reserved", o => true);
            SelectAwaitingIssuanceTabCommand = new RelayCommand(o => CurrentTab = "AwaitingIssuance", o => true);
            SelectIssuedTabCommand = new RelayCommand(o => CurrentTab = "Issued", o => true);
            SelectCancelledTabCommand = new RelayCommand(o => CurrentTab = "Cancelled", o => true);

            Mediator.Instance.PartsTabButtonChanged += OnTabButtonChanged;
            Mediator.Instance.ReservationButtonChanged += OnTabButtonChanged;

            CurrentTab = "Reserved";
        }

        private void NavigateToTable(string tabName)
        {
            switch (tabName)
            {
                case "Reserved":
                    _tableNavigation.NavigateTo<ReservedPartsTableViewModel>();
                    break;
                case "AwaitingIssuance":
                    _tableNavigation.NavigateTo<PartsAwaitingIssuanceTableViewModel>();
                    break;
                case "Issued":
                    _tableNavigation.NavigateTo<IssuedPartsTableViewModel>();
                    break;
                case "Cancelled":
                    _tableNavigation.NavigateTo<CancelledReservationTableViewModel>();
                    break;
            }
        }

        private void OnTabButtonChanged(string button)
        {
            CurrentTab = button;
        }
    }
}
