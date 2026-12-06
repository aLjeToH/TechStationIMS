using System.Collections.ObjectModel;
using TechStationIMS.WPF.Core;
using TechStationIMS.WPF.MVVM.Model;
using TechStationIMS.WPF.MVVM.ViewModel.Modal;
using TechStationIMS.WPF.Services;

namespace TechStationIMS.WPF.MVVM.ViewModel.Warehouse
{
    public class StorageCellsTableViewModel : Core.ViewModel
    {
        private readonly IModalNavigationService _modalNavigation;
        private readonly ILoadDataService _loadDataService;
        private readonly IFilterService _filterService;
        private readonly IUpdateDataService _updateDataService;
        private readonly IDeleteDataService _deleteDataService;
        private readonly IWarehouseStockMovementService _warehouseStockMovementService;
        private readonly IValidationService _validationService;
        private ObservableCollection<Storage_cell> _cells = new ObservableCollection<Storage_cell>();
        private ObservableCollection<Storage_cell> _cellsStore = new ObservableCollection<Storage_cell>();
        private ObservableCollection<Storage_zone> _zones = new ObservableCollection<Storage_zone>();
        private string _filter;
        private bool _isEmpty;
        private bool _isFilterPanelVisible;
        private double _filterPanelWidth;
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
        public ObservableCollection<Storage_zone> Zones
        {
            get => _zones;
            set
            {
                _zones = value;
                OnPropertyChanged(nameof(Zones));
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
        private Storage_cell _selectedCell;
        private Stock_balance _selectedBalance;
        public Stock_balance SelectedBalance
        {
            get => _selectedBalance;
            set
            {
                _selectedBalance = value;
                OnPropertyChanged(nameof(SelectedBalance));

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
        public ObservableCollection<Storage_cell> Cells
        {
            get => _cells;
            set
            {
                _cells = value;
                OnPropertyChanged(nameof(Cells));
            }
        }
        public string? Filter
        {
            get => _filter;
            set
            {
                _filter = value;
                OnPropertyChanged(nameof(Filter));
                _ = FilterCellsAsync();
            }
        }
        public Storage_cell SelectedCell
        {
            get => _selectedCell;
            set
            {
                _selectedCell = value;
                OnPropertyChanged(nameof(SelectedCell));
                SelectedBalance = null;
            }
        }
        // Command to open Move Batch Between Cells Form
        public RelayCommand OpenMoveBatchBetweenCellsFormCommand { get; set; }
        // Command to open the Add Brand Form
        public RelayCommand OpenAddCellFormCommand { get; set; }
        // Command to open the Edit Brand Form
        public RelayCommand OpenEditCellFormCommand { get; set; }
        // Command to open the Delete Brand Form
        public RelayCommand OpenDeleteCellFormCommand { get; set; }
        // Command to clear filter textbox
        public RelayCommand ClearFilterCommand { get; set; }
        // Command to toggle filter panel visibility
        public RelayCommand ToggleFilterPanelCommand { get; set; }
        // Command to multiple filter
        public RelayCommand FilterPartsCommand { get; set; }
        // Command to cancel multiple filter
        public RelayCommand CancelFilterPartsCommand { get; set; }

        public StorageCellsTableViewModel(ILoadDataService loadDataService,
                                          IFilterService filterService,
                                          IModalNavigationService modalNavigation,
                                          IUpdateDataService updateDataService,
                                          IDeleteDataService deleteDataService,
                                          IValidationService validationService,
                                          IWarehouseStockMovementService warehouseStockMovementService)
        {
            _modalNavigation = modalNavigation;
            _loadDataService = loadDataService;
            _filterService = filterService;
            _updateDataService = updateDataService;
            _deleteDataService = deleteDataService;
            _validationService = validationService;
            _warehouseStockMovementService = warehouseStockMovementService;

            _modalNavigation.ModalClosed += OnModalClosed;
            Mediator.Instance.StorageCellsUpdated += async () => await LoadCellsAsync();

            ToggleFilterPanelCommand = new RelayCommand(o => ToggleFilterPanel(), o => true);
            OpenAddCellFormCommand = new RelayCommand(o => _modalNavigation.ShowModal<AddCellFormViewModel>(320, 600), o => true);
            OpenEditCellFormCommand = new RelayCommand(o => OpenEditCellForm(), o => SelectedCell != null);
            OpenDeleteCellFormCommand = new RelayCommand(o => OpenDeleteCellForm(), o => SelectedCell != null);
            OpenMoveBatchBetweenCellsFormCommand = new RelayCommand(o => OpenMoveBatchBetweenCellsForm(), o => SelectedBalance != null);
            ClearFilterCommand = new RelayCommand(o => Filter = null, o => Filter != null);
            FilterPartsCommand = new RelayCommand(o => FilterCellsAsync(), o => true);
            CancelFilterPartsCommand = new RelayCommand(o => CancelFilterCellsAsync(), o => true);

            _ = LoadCellsAsync();
        }

        private async Task LoadCellsAsync()
        {
            var cellsList = await _loadDataService.GetStorageCellsAsync();
            Cells = new ObservableCollection<Storage_cell>(cellsList);
            _cellsStore = Cells;

            IsEmpty = !Cells.Any();
        }

        private void OpenMoveBatchBetweenCellsForm()
        {
            if (SelectedBalance == null) return;
            var moveViewModel = new MoveBatchBetweenCellsFormViewModel(_modalNavigation, _loadDataService, _warehouseStockMovementService)
            {
                BatchCode = SelectedBalance.Batch_code,
                CurrentCell = SelectedCell,
                FromCell = SelectedCell.ToString()
            };

            _modalNavigation.ShowModal(330, 600, moveViewModel);
        }

        private async Task FilterCellsAsync()
        {
            var filteredCells = await Task.Run(() => _cellsStore.AsEnumerable());

            filteredCells = await Task.Run(() => _filterService.ApplyCellsFilter(filteredCells, Filter));
            filteredCells = await Task.Run(() => _filterService.ApplyCellsFilter(filteredCells, Zones));

            Cells = new ObservableCollection<Storage_cell>(filteredCells);

            IsEmpty = !Cells.Any();
        }

        private async Task LoadFiltersAsync()
        {
            var zonesList = await _loadDataService.GetStorageZonesAsync();
            Zones = new ObservableCollection<Storage_zone>(zonesList);
        }

        private async Task CancelFilterCellsAsync()
        {
            await LoadFiltersAsync();
            await FilterCellsAsync();
        }

        private void OpenEditCellForm()
        {
            if (SelectedCell == null) return;
            var editViewModel = new EditCellFormViewModel(_modalNavigation, _updateDataService, _loadDataService, _validationService)
            {
                ZoneCode = SelectedCell.Zone_code,
                CellCode = SelectedCell.Cell_code,
                MaxCapacity = SelectedCell.Max_capacity
            };

            _modalNavigation.ShowModal(240, 600, editViewModel);
        }

        private void OpenDeleteCellForm()
        {
            if (SelectedCell == null) return;

            var deleteViewModel = new DeleteFormViewModel(_modalNavigation, _deleteDataService)
            {
                CellToDelete = SelectedCell,
                Message = "Ви впевнені, що хочете видалити цю комірку?"
            };

            _modalNavigation.ShowModal(200, 300, deleteViewModel);
        }

        private async void OnModalClosed(object sender, EventArgs e)
        {
            await LoadCellsAsync();
            await FilterCellsAsync();
        }

        private void ToggleFilterPanel()
        {
            IsFilterPanelVisible = !IsFilterPanelVisible;
        }
    }
}
