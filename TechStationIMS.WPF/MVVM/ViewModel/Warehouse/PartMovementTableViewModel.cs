using System.Collections.ObjectModel;
using TechStationIMS.WPF.Core;
using TechStationIMS.WPF.MVVM.Model;
using TechStationIMS.WPF.Services;

namespace TechStationIMS.WPF.MVVM.ViewModel.Warehouse
{
    public class PartMovementTableViewModel : Core.ViewModel
    {
        private readonly IModalNavigationService _modalNavigation;
        private readonly ILoadDataService _loadDataService;
        private readonly IFilterService _filterService;
        private readonly IWarehouseStockMovementService _warehouseStockMovementService;
        private ObservableCollection<Part_movement> _movements = new ObservableCollection<Part_movement>();
        private ObservableCollection<Part_movement> _movementsStore = new ObservableCollection<Part_movement>();
        private ObservableCollection<Storage_zone> _fromZones = new ObservableCollection<Storage_zone>();
        private ObservableCollection<Storage_zone> _toZones = new ObservableCollection<Storage_zone>();
        private DateTime? _selectedSingleDate;
        private DateTime? _selectedStartDate;
        private DateTime? _selectedFinishDate;
        private string _filterErrorMessage;
        private string _filter;
        private bool _isEmpty;
        private bool _isFilterPanelVisible;
        private double _filterPanelWidth;
        private bool _isMovingBetweenCells;
        private bool _isDistributionForStorage;
        private bool _isReserved;
        private bool _isCancelReservation;
        private bool _isIssueToMechanic;
        public bool IsMovingBetweenCells
        {
            get => _isMovingBetweenCells;
            set
            {
                _isMovingBetweenCells = value;
                OnPropertyChanged();
            }
        }
        public bool IsDistributionForStorage
        {
            get => _isDistributionForStorage;
            set
            {
                _isDistributionForStorage = value;
                OnPropertyChanged();
            }
        }
        public bool IsReserved
        {
            get => _isReserved;
            set
            {
                _isReserved = value;
                OnPropertyChanged();
            }
        }
        public bool IsCancelReservation
        {
            get => _isCancelReservation;
            set
            {
                _isCancelReservation = value;
                OnPropertyChanged();
            }
        }
        public bool IsIssueToMechanic
        {
            get => _isIssueToMechanic;
            set
            {
                _isIssueToMechanic = value;
                OnPropertyChanged();
            }
        }
        public bool IsFilterPanelVisible
        {
            get => _isFilterPanelVisible;
            set
            {
                _isFilterPanelVisible = value;
                OnPropertyChanged();
                FilterPanelWidth = _isFilterPanelVisible ? 250 : 0;
                _ = LoadFiltersAsync();
            }
        }
        public double FilterPanelWidth
        {
            get => _filterPanelWidth;
            set
            {
                _filterPanelWidth = value;
                OnPropertyChanged();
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
        public ObservableCollection<Part_movement> Movements
        {
            get => _movements;
            set
            {
                _movements = value;
                OnPropertyChanged(nameof(Movements));
            }
        }
        public ObservableCollection<Storage_zone> FromZones
        {
            get => _fromZones;
            set
            {
                _fromZones = value;
                OnPropertyChanged(nameof(FromZones));
            }
        }
        public ObservableCollection<Storage_zone> ToZones
        {
            get => _toZones;
            set
            {
                _toZones = value;
                OnPropertyChanged(nameof(ToZones));
            }
        }
        public string? Filter
        {
            get => _filter;
            set
            {
                _filter = value;
                OnPropertyChanged(nameof(Filter));
                _ = FilterMovementsAsync();
            }
        }
        public DateTime? SelectedSingleDate
        {
            get => _selectedSingleDate;
            set
            {
                _selectedSingleDate = value;
                OnPropertyChanged(nameof(SelectedSingleDate));
            }
        }
        public DateTime? SelectedStartDate
        {
            get => _selectedStartDate;
            set
            {
                _selectedStartDate = value;
                OnPropertyChanged(nameof(SelectedStartDate));
            }
        }
        public DateTime? SelectedFinishDate
        {
            get => _selectedFinishDate;
            set
            {
                _selectedFinishDate = value;
                OnPropertyChanged(nameof(SelectedFinishDate));
            }
        }
        public string? FilterErrorMessage
        {
            get => _filterErrorMessage;
            set
            {
                _filterErrorMessage = value;
                OnPropertyChanged(nameof(FilterErrorMessage));
            }
        }
        // Command to toggle filter panel visibility
        public RelayCommand ToggleFilterPanelCommand { get; set; }
        // Command to multiple filter
        public RelayCommand FilterMovementsCommand { get; set; }
        // Command to cancel multiple filter
        public RelayCommand CancelFilterMovementsCommand { get; set; }
        // Command to clear filter textbox
        public RelayCommand ClearFilterCommand { get; set; }
        public RelayCommand ClearSingleDateCommand { get; set; }
        public RelayCommand ClearStartDateCommand { get; set; }
        public RelayCommand ClearFinishDateCommand { get; set; }

        public PartMovementTableViewModel(ILoadDataService loadDataService,
                                          IFilterService filterService,
                                          IModalNavigationService modalNavigation,
                                          IWarehouseStockMovementService warehouseStockMovementService)
        {
            _modalNavigation = modalNavigation;
            _loadDataService = loadDataService;
            _filterService = filterService;
            _warehouseStockMovementService = warehouseStockMovementService;

            _modalNavigation.ModalClosed += OnModalClosed;
            Mediator.Instance.StorageCellsUpdated += async () => await LoadMovementsAsync();

            ToggleFilterPanelCommand = new RelayCommand(o => ToggleFilterPanel(), o => true);
            FilterMovementsCommand = new RelayCommand(o => FilterMovementsAsync(), o => true);
            CancelFilterMovementsCommand = new RelayCommand(o => CancelFilterMovementsAsync(), o => true);
            ClearFilterCommand = new RelayCommand(o => Filter = null, o => Filter != null);
            ClearSingleDateCommand = new RelayCommand(o => SelectedSingleDate = null, o => SelectedSingleDate != null);
            ClearStartDateCommand = new RelayCommand(o => SelectedStartDate = null, o => SelectedStartDate != null);
            ClearFinishDateCommand = new RelayCommand(o => SelectedFinishDate = null, o => SelectedFinishDate != null);

            _ = LoadMovementsAsync();
        }

        private async Task LoadMovementsAsync()
        {
            var movementsList = await _loadDataService.GetPartMovementsAsync();
            Movements = new ObservableCollection<Part_movement>(movementsList);
            _movementsStore = Movements;

            IsEmpty = !Movements.Any();
        }

        private async Task LoadFiltersAsync()
        {
            var zonesList = await _loadDataService.GetStorageZonesAsync();
            FromZones = new ObservableCollection<Storage_zone>(
                zonesList.Select(z => new Storage_zone(z.Zone_code, z.Zone_name, z.Categories))
            );

            ToZones = new ObservableCollection<Storage_zone>(
                zonesList.Select(z => new Storage_zone(z.Zone_code, z.Zone_name, z.Categories))
            );

            IsDistributionForStorage = false;
            IsMovingBetweenCells = false;
            IsReserved = false;
            IsCancelReservation = false;
            IsIssueToMechanic = false;
            SelectedSingleDate = null;
            SelectedStartDate = null;
            SelectedFinishDate = null;
        }

        private async Task FilterMovementsAsync()
        {
            if (SelectedSingleDate != null && (SelectedStartDate != null || SelectedFinishDate != null))
            {
                FilterErrorMessage = "Введіть точну дату АБО проміжок дат!"; return;
            }
            else if (SelectedStartDate != null && SelectedFinishDate != null && SelectedStartDate >= SelectedFinishDate)
            {
                FilterErrorMessage = "Неможливий проміжок дат!";
                return;
            }
            else if (SelectedSingleDate != null && SelectedStartDate == null && SelectedFinishDate == null)
            {
                FilterErrorMessage = null;

                var filteredMovements = await Task.Run(() => _movementsStore.AsEnumerable());

                filteredMovements = await Task.Run(() => _filterService.ApplyMovementsFilter(filteredMovements, Filter));
                filteredMovements = await Task.Run(() => _filterService.ApplyMovementsFilter(filteredMovements, SelectedSingleDate));
                filteredMovements = await Task.Run(() => _filterService.ApplyMovementsByFromZoneFilter(filteredMovements, FromZones));
                filteredMovements = await Task.Run(() => _filterService.ApplyMovementsByToZoneFilter(filteredMovements, ToZones));

                List<string> selectedTypes = new List<string>();

                if (IsDistributionForStorage)
                    selectedTypes.Add("Розподіл на зберігання");
                if (IsMovingBetweenCells)
                    selectedTypes.Add("Переміщення між комірками");
                if (IsReserved)
                    selectedTypes.Add("Резервування");
                if (IsCancelReservation)
                    selectedTypes.Add("Скасування резервування");
                if (IsIssueToMechanic)
                    selectedTypes.Add("Видача механіку");

                if (selectedTypes.Any())
                {
                    filteredMovements = filteredMovements
                        .Where(b => selectedTypes.Contains(b.Movement_type));
                }

                Movements = new ObservableCollection<Part_movement>(filteredMovements);

                IsEmpty = !Movements.Any();
            }
            else if (SelectedSingleDate == null && SelectedStartDate != null && SelectedFinishDate != null)
            {
                FilterErrorMessage = null;

                var filteredMovements = await Task.Run(() => _movementsStore.AsEnumerable());

                filteredMovements = await Task.Run(() => _filterService.ApplyMovementsFilter(filteredMovements, Filter));
                filteredMovements = await Task.Run(() => _filterService.ApplyMovementsFilter(filteredMovements, SelectedStartDate, SelectedFinishDate));
                filteredMovements = await Task.Run(() => _filterService.ApplyMovementsByFromZoneFilter(filteredMovements, FromZones));
                filteredMovements = await Task.Run(() => _filterService.ApplyMovementsByToZoneFilter(filteredMovements, ToZones));

                List<string> selectedTypes = new List<string>();

                if (IsDistributionForStorage)
                    selectedTypes.Add("Розподіл на зберігання");
                if (IsMovingBetweenCells)
                    selectedTypes.Add("Переміщення між комірками");
                if (IsReserved)
                    selectedTypes.Add("Резервування");
                if (IsCancelReservation)
                    selectedTypes.Add("Скасування резервування");
                if (IsIssueToMechanic)
                    selectedTypes.Add("Видача механіку");

                if (selectedTypes.Any())
                {
                    filteredMovements = filteredMovements
                        .Where(b => selectedTypes.Contains(b.Movement_type));
                }

                Movements = new ObservableCollection<Part_movement>(filteredMovements);

                IsEmpty = !Movements.Any();
            }
            else if (SelectedSingleDate == null && SelectedStartDate != null && SelectedFinishDate == null)
            {
                FilterErrorMessage = null;

                var filteredMovements = await Task.Run(() => _movementsStore.AsEnumerable());

                filteredMovements = await Task.Run(() => _filterService.ApplyMovementsFilter(filteredMovements, Filter));
                filteredMovements = await Task.Run(() => _filterService.ApplyMovementsFilter(filteredMovements, SelectedStartDate, SelectedFinishDate, isStartOnly: true));
                filteredMovements = await Task.Run(() => _filterService.ApplyMovementsByFromZoneFilter(filteredMovements, FromZones));
                filteredMovements = await Task.Run(() => _filterService.ApplyMovementsByToZoneFilter(filteredMovements, ToZones));

                List<string> selectedTypes = new List<string>();

                if (IsDistributionForStorage)
                    selectedTypes.Add("Розподіл на зберігання");
                if (IsMovingBetweenCells)
                    selectedTypes.Add("Переміщення між комірками");
                if (IsReserved)
                    selectedTypes.Add("Резервування");
                if (IsCancelReservation)
                    selectedTypes.Add("Скасування резервування");
                if (IsIssueToMechanic)
                    selectedTypes.Add("Видача механіку");

                if (selectedTypes.Any())
                {
                    filteredMovements = filteredMovements
                        .Where(b => selectedTypes.Contains(b.Movement_type));
                }

                Movements = new ObservableCollection<Part_movement>(filteredMovements);

                IsEmpty = !Movements.Any();
            }
            else if (SelectedSingleDate == null && SelectedStartDate == null && SelectedFinishDate != null)
            {
                FilterErrorMessage = null;

                var filteredMovements = await Task.Run(() => _movementsStore.AsEnumerable());

                filteredMovements = await Task.Run(() => _filterService.ApplyMovementsFilter(filteredMovements, Filter));
                filteredMovements = await Task.Run(() => _filterService.ApplyMovementsFilter(filteredMovements, SelectedStartDate, SelectedFinishDate, isEndOnly: true));
                filteredMovements = await Task.Run(() => _filterService.ApplyMovementsByFromZoneFilter(filteredMovements, FromZones));
                filteredMovements = await Task.Run(() => _filterService.ApplyMovementsByToZoneFilter(filteredMovements, ToZones));

                List<string> selectedTypes = new List<string>();

                if (IsDistributionForStorage)
                    selectedTypes.Add("Розподіл на зберігання");
                if (IsMovingBetweenCells)
                    selectedTypes.Add("Переміщення між комірками");
                if (IsReserved)
                    selectedTypes.Add("Резервування");
                if (IsCancelReservation)
                    selectedTypes.Add("Скасування резервування");
                if (IsIssueToMechanic)
                    selectedTypes.Add("Видача механіку");

                if (selectedTypes.Any())
                {
                    filteredMovements = filteredMovements
                        .Where(b => selectedTypes.Contains(b.Movement_type));
                }

                Movements = new ObservableCollection<Part_movement>(filteredMovements);

                IsEmpty = !Movements.Any();
            }
            else
            {
                FilterErrorMessage = null;

                var filteredMovements = await Task.Run(() => _movementsStore.AsEnumerable());

                filteredMovements = await Task.Run(() => _filterService.ApplyMovementsFilter(filteredMovements, Filter));
                filteredMovements = await Task.Run(() => _filterService.ApplyMovementsByFromZoneFilter(filteredMovements, FromZones));
                filteredMovements = await Task.Run(() => _filterService.ApplyMovementsByToZoneFilter(filteredMovements, ToZones));

                List<string> selectedTypes = new List<string>();

                if (IsDistributionForStorage)
                    selectedTypes.Add("Розподіл на зберігання");
                if (IsMovingBetweenCells)
                    selectedTypes.Add("Переміщення між комірками");
                if (IsReserved)
                    selectedTypes.Add("Резервування");
                if (IsCancelReservation)
                    selectedTypes.Add("Скасування резервування");
                if (IsIssueToMechanic)
                    selectedTypes.Add("Видача механіку");

                if (selectedTypes.Any())
                {
                    filteredMovements = filteredMovements
                        .Where(b => selectedTypes.Contains(b.Movement_type));
                }

                Movements = new ObservableCollection<Part_movement>(filteredMovements);

                IsEmpty = !Movements.Any();
            }
        }

        private async Task CancelFilterMovementsAsync()
        {
            await LoadFiltersAsync();
            await FilterMovementsAsync();
        }

        private async void OnModalClosed(object sender, EventArgs e)
        {
            await LoadMovementsAsync();
            await FilterMovementsAsync();
        }

        private void ToggleFilterPanel()
        {
            IsFilterPanelVisible = !IsFilterPanelVisible;
        }
    }
}
