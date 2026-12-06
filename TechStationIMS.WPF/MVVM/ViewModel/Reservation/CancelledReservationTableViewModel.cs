using System.Collections.ObjectModel;
using System.Windows.Input;
using TechStationIMS.WPF.Core;
using TechStationIMS.WPF.MVVM.Model;
using TechStationIMS.WPF.Services;

namespace TechStationIMS.WPF.MVVM.ViewModel.Reservation
{
    public class CancelledReservationTableViewModel : Core.ViewModel
    {
        private readonly IModalNavigationService _modalNavigation;
        private readonly ILoadDataService _loadDataService;
        private readonly IFilterService _filterService;
        private ObservableCollection<Part_reservation> _reservations = new ObservableCollection<Part_reservation>();
        private ObservableCollection<Part_reservation> _reservationsStore = new ObservableCollection<Part_reservation>();
        private string _filter;
        private bool _isEmpty;
        private Part_reservation _selectedReservation;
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
                CommandManager.InvalidateRequerySuggested();
            }
        }
        public RelayCommand ClearFilterCommand { get; set; }

        public CancelledReservationTableViewModel(ILoadDataService loadDataService,
                                                  IFilterService filterService,
                                                  IModalNavigationService modalNavigation)
        {
            _modalNavigation = modalNavigation;
            _loadDataService = loadDataService;
            _filterService = filterService;

            _modalNavigation.ModalClosed += OnModalClosed;

            ClearFilterCommand = new RelayCommand(o => Filter = null, o => Filter != null);

            _ = LoadReservationsAsync();
        }

        private async Task LoadReservationsAsync()
        {
            var reservationsList = await _loadDataService.GetPartReservationsAsync();
            reservationsList = reservationsList.Where(b => b.Status == "Скасовано").ToList();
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

        private async void OnModalClosed(object sender, EventArgs e)
        {
            await LoadReservationsAsync();
        }
    }
}
