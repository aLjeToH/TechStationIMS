using System.Collections.ObjectModel;
using System.Windows.Input;
using TechStationIMS.WPF.Core;
using TechStationIMS.WPF.MVVM.Model;
using TechStationIMS.WPF.MVVM.ViewModel.Modal;
using TechStationIMS.WPF.Services;

namespace TechStationIMS.WPF.MVVM.ViewModel.Reservation
{
    public class ReservedPartsTableViewModel : Core.ViewModel
    {
        private readonly IModalNavigationService _modalNavigation;
        private readonly ILoadDataService _loadDataService;
        private readonly IFilterService _filterService;
        private readonly IUpdateDataService _updateDataService;
        private readonly IWarehouseStockMovementService _warehouseStockMovementService;
        private ObservableCollection<Part_reservation> _reservations = new ObservableCollection<Part_reservation>();
        private ObservableCollection<Part_reservation> _reservationsStore = new ObservableCollection<Part_reservation>();
        private string _filter;
        private bool _isEmpty;
        private Part_reservation _selectedReservation;
        private bool _isAddButtonVisible;
        private bool _isEditButtonVisible;
        public bool IsAddButtonVisible
        {
            get => _isAddButtonVisible;
            set
            {
                _isAddButtonVisible = value;
                OnPropertyChanged(nameof(IsAddButtonVisible));
            }
        }
        public bool IsEditButtonVisible
        {
            get => _isEditButtonVisible;
            set
            {
                _isEditButtonVisible = value;
                OnPropertyChanged(nameof(IsEditButtonVisible));
            }
        }
        public bool IsEmpty
        {
            get => _isEmpty;
            set
            {
                _isEmpty = value;
                OnPropertyChanged(nameof(IsEmpty));
            }
        }
        public ObservableCollection<Part_reservation> Reservations
        {
            get => _reservations;
            set
            {
                _reservations = value;
                OnPropertyChanged(nameof(Reservations));
            }
        }
        public string? Filter
        {
            get => _filter;
            set
            {
                _filter = value;
                OnPropertyChanged(nameof(Filter));
                _ = FilterReservationsAsync();
            }
        }
        public Part_reservation SelectedReservation
        {
            get => _selectedReservation;
            set
            {
                _selectedReservation = value;
                OnPropertyChanged(nameof(SelectedReservation));
            }
        }

        // Command to open the Add Reservation Form
        public RelayCommand OpenAddReservationFormCommand { get; set; }
        // Command to open the Edit Reservation Form
        public RelayCommand OpenEditReservationFormCommand { get; set; }
        // Command to open the Cancel Reservation Form
        public RelayCommand OpenCancelReservationFormCommand { get; set; }
        // Command to clear filter textbox
        public RelayCommand ClearFilterCommand { get; set; }

        public ReservedPartsTableViewModel(ILoadDataService loadDataService,
                                           IFilterService filterService,
                                           IModalNavigationService modalNavigation,
                                           IUpdateDataService updateDataService,
                                           IWarehouseStockMovementService warehouseStockMovementService)
        {
            _modalNavigation = modalNavigation;
            _loadDataService = loadDataService;
            _filterService = filterService;
            _updateDataService = updateDataService;
            _warehouseStockMovementService = warehouseStockMovementService;

            _modalNavigation.ModalClosed += OnModalClosed;
            Mediator.Instance.UserAuthenticated += OnUserAuthenticated;

            OpenAddReservationFormCommand = new RelayCommand(o => _modalNavigation.ShowModal<AddReservationFormViewModel>(330, 610), o => true);
            OpenEditReservationFormCommand = new RelayCommand(o => OpenEditReservationForm(), o => SelectedReservation != null);
            OpenCancelReservationFormCommand = new RelayCommand(o => OpenCancelReservationForm(), o => SelectedReservation != null);
            ClearFilterCommand = new RelayCommand(o => Filter = null, o => Filter != null);

            _ = LoadReservationsAsync();
        }

        private void OnUserAuthenticated(string login)
        {
            if (login == "mechanic")
            {
                IsEditButtonVisible = false;
                IsAddButtonVisible = true;
            }
            if (login == "operator")
            {
                IsAddButtonVisible = false;
                IsEditButtonVisible = true;
            }
            if (login == "manager")
            {
                IsEditButtonVisible = false;
                IsAddButtonVisible = false;
            }
            if (login == "admin")
            {
                IsEditButtonVisible = true;
                IsAddButtonVisible = true;
            }
        }

        private async Task LoadReservationsAsync()
        {
            var reservationsList = await _loadDataService.GetPartReservationsAsync();
            reservationsList = reservationsList.Where(b => b.Status == "Зарезервовано").ToList();
            Reservations = new ObservableCollection<Part_reservation>(reservationsList);
            _reservationsStore = Reservations;

            IsEmpty = !Reservations.Any();
        }

        private async Task FilterReservationsAsync()
        {
            var filteredReservations = await Task.Run(() => _reservationsStore.AsEnumerable());

            filteredReservations = await Task.Run(() => _filterService.ApplyReservationsFilter(filteredReservations, Filter));

            Reservations = new ObservableCollection<Part_reservation>(filteredReservations);

            IsEmpty = !Reservations.Any();
        }

        private void OpenEditReservationForm()
        {
            if (SelectedReservation == null) return;

            var editViewModel = new EditReservationStatusViewModel(_modalNavigation, _updateDataService)
            {
                PartReservation = SelectedReservation
            };

            _modalNavigation.ShowModal(220, 350, editViewModel);
        }

        private void OpenCancelReservationForm()
        {
            if (SelectedReservation == null) return;

            var cancelViewModel = new CancelReservationViewModel(_modalNavigation, _warehouseStockMovementService)
            {
                ReservationCode = SelectedReservation.Reservation_code
            };

            _modalNavigation.ShowModal(200, 350, cancelViewModel);
        }

        private async void OnModalClosed(object sender, EventArgs e)
        {
            await LoadReservationsAsync();
        }
    }
}
