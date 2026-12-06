using System.Collections.ObjectModel;
using System.Windows.Input;
using TechStationIMS.WPF.Core;
using TechStationIMS.WPF.MVVM.Model;
using TechStationIMS.WPF.Services;

namespace TechStationIMS.WPF.MVVM.ViewModel.Warehouse
{
	public class PartStorageStockTableViewModel : Core.ViewModel
	{
		private readonly IModalNavigationService _modalNavigation;
		private readonly ILoadDataService _loadDataService;
		private readonly IFilterService _filterService;
		private ObservableCollection<Part_storage_stock> _parts = new ObservableCollection<Part_storage_stock>();
		private ObservableCollection<Part_storage_stock> _partsStore = new ObservableCollection<Part_storage_stock>();
        private ObservableCollection<Storage_zone> _zones = new ObservableCollection<Storage_zone>();
        private string _filter;
		private bool _isEmpty;
		private bool _isFilterPanelVisible;
		private double _filterPanelWidth;
		private Part_storage_stock _selectedPart;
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
		public ObservableCollection<Part_storage_stock> Parts
		{
			get => _parts;
			set
			{
				_parts = value;
				OnPropertyChanged(nameof(Parts));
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
        public string? Filter
		{
			get => _filter;
			set
			{
				_filter = value;
				OnPropertyChanged(nameof(Filter));
				_ = FilterPartsAsync();
			}
		}
		public Part_storage_stock SelectedPart
		{
			get => _selectedPart;
			set
			{
				_selectedPart = value;
				OnPropertyChanged(nameof(SelectedPart));
				CommandManager.InvalidateRequerySuggested();
			}
		}
		// Command to toggle filter panel visibility
		public RelayCommand ToggleFilterPanelCommand { get; set; }
		// Command to multiple filter
		public RelayCommand FilterPartsCommand { get; set; }
		// Command to cancel multiple filter
		public RelayCommand CancelFilterPartsCommand { get; set; }
		// Command to view part in warehouse
		public RelayCommand ViewDetailsCommand { get; set; }
		// Command to clear filter textbox
		public RelayCommand ClearFilterCommand { get; set; }

		public PartStorageStockTableViewModel(ILoadDataService loadDataService,
											  IFilterService filterService,
											  IModalNavigationService modalNavigation)
		{
			_modalNavigation = modalNavigation;
			_loadDataService = loadDataService;
			_filterService = filterService;

			_modalNavigation.ModalClosed += OnModalClosed;
			Mediator.Instance.SelectedStockChanged += OnSelectedChanged;
            Mediator.Instance.StorageCellsUpdated += async () => await LoadPartsAsync();

            ToggleFilterPanelCommand = new RelayCommand(o => ToggleFilterPanel(), o => true);
			FilterPartsCommand = new RelayCommand(o => FilterPartsAsync(), o => true);
			CancelFilterPartsCommand = new RelayCommand(o => CancelFilterPartsAsync(), o => true);
			ViewDetailsCommand = new RelayCommand(o => ViewPartDetails(), o => SelectedPart != null);
			ClearFilterCommand = new RelayCommand(o => Filter = null, o => Filter != null);

			_ = LoadPartsAsync();
		}

		private void OnSelectedChanged(string PartName)
		{
			Filter = PartName;
		}

		private void ViewPartDetails()
		{
			Mediator.Instance.ChangeSelectedPart(SelectedPart.SKU_code);
			Mediator.Instance.ChangeMenuButton("Parts");
			Mediator.Instance.PartsWarehouseChangeTabButton("Parts", "WarehouseStockTable");
		}

		private async Task LoadPartsAsync()
		{
			var partsList = await _loadDataService.GetPartStorageStockAsync();
			Parts = new ObservableCollection<Part_storage_stock>(partsList);
			_partsStore = Parts;

			IsEmpty = !Parts.Any();
		}

		private async Task LoadFiltersAsync()
		{
			var zonesList = await _loadDataService.GetStorageZonesAsync();
            Zones = new ObservableCollection<Storage_zone>(zonesList);
		}

		private async Task FilterPartsAsync()
		{
			var filteredParts = await Task.Run(() => _partsStore.AsEnumerable());

			filteredParts = await Task.Run(() => _filterService.ApplyPartsStorageStockFilter(filteredParts, Zones));
			filteredParts = await Task.Run(() => _filterService.ApplyPartsStorageStockFilter(filteredParts, Filter));

			Parts = new ObservableCollection<Part_storage_stock>(filteredParts);

			IsEmpty = !Parts.Any();
		}

		private async Task CancelFilterPartsAsync()
		{
			await LoadFiltersAsync();
			await FilterPartsAsync();
		}

		private async void OnModalClosed(object sender, EventArgs e)
		{
			await LoadPartsAsync();
			await FilterPartsAsync();
		}

		private void ToggleFilterPanel()
		{
			IsFilterPanelVisible = !IsFilterPanelVisible;
		}
	}
}
