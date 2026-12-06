using System.Collections.ObjectModel;
using System.Windows.Input;
using TechStationIMS.WPF.Core;
using TechStationIMS.WPF.MVVM.Model;
using TechStationIMS.WPF.MVVM.ViewModel.Modal;
using TechStationIMS.WPF.Services;

namespace TechStationIMS.WPF.MVVM.ViewModel.Warehouse
{
    public class StorageZonesTableViewModel : Core.ViewModel
    {
        private readonly IModalNavigationService _modalNavigation;
        private readonly ILoadDataService _loadDataService;
        private readonly IFilterService _filterService;
        private readonly IUpdateDataService _updateDataService;
        private readonly IDeleteDataService _deleteDataService;
        private ObservableCollection<Storage_zone> _zones = new ObservableCollection<Storage_zone>();
        private ObservableCollection<Storage_zone> _zonesStore = new ObservableCollection<Storage_zone>();
        private string _filter;
        private bool _isEmpty;
        private Storage_zone _selectedZone;
        public bool IsEmpty
        {
            get => _isEmpty;
            set
            {
                _isEmpty = value;
                OnPropertyChanged(nameof(IsEmpty));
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
                _ = FilterZonesAsync();
            }
        }
        public Storage_zone SelectedZone
        {
            get => _selectedZone;
            set
            {
                _selectedZone = value;
                OnPropertyChanged(nameof(SelectedZone));
                CommandManager.InvalidateRequerySuggested();
            }
        }

        // Command to open the Add Zone Form
        public RelayCommand OpenAddZoneFormCommand { get; set; }
        // Command to open the Edit Zone Form
        public RelayCommand OpenEditZoneFormCommand { get; set; }
        // Command to open the Delete Zone Form
        public RelayCommand OpenDeleteZoneFormCommand { get; set; }
        // Command to filter
        public RelayCommand FilterZonesCommand { get; set; }
        // Command to clear filter textbox
        public RelayCommand ClearFilterCommand { get; set; }

        public StorageZonesTableViewModel(ILoadDataService loadDataService,
                                          IFilterService filterService,
                                          IModalNavigationService modalNavigation,
                                          IUpdateDataService updateDataService,
                                          IDeleteDataService deleteDataService)
        {
            _modalNavigation = modalNavigation;
            _loadDataService = loadDataService;
            _filterService = filterService;
            _updateDataService = updateDataService;
            _deleteDataService = deleteDataService;

            _modalNavigation.ModalClosed += OnModalClosed;

            OpenAddZoneFormCommand = new RelayCommand(o => _modalNavigation.ShowModal<AddStorageZoneFormViewModel>(250, 600), o => true);
            FilterZonesCommand = new RelayCommand(o => FilterZonesAsync(), o => true);
            OpenEditZoneFormCommand = new RelayCommand(o => OpenEditZoneForm(), o => SelectedZone != null);
            OpenDeleteZoneFormCommand = new RelayCommand(o => OpenDeleteZoneForm(), o => SelectedZone != null);
            ClearFilterCommand = new RelayCommand(o => Filter = null, o => Filter != null);

            _ = LoadZonesAsync();
        }

        private async Task LoadZonesAsync()
        {
            var zonesList = await _loadDataService.GetStorageZonesWithCategoriesAsync();
            Zones = new ObservableCollection<Storage_zone>(zonesList);
            _zonesStore = Zones;

            IsEmpty = !Zones.Any();
        }

        private async Task FilterZonesAsync()
        {
            var filteredZones = await Task.Run(() => _zonesStore.AsEnumerable());

            filteredZones = await Task.Run(() => _filterService.ApplyStorageZonesWithCategoriesFilter(filteredZones, Filter));

            Zones = new ObservableCollection<Storage_zone>(filteredZones);

            IsEmpty = !Zones.Any();
        }

        private void OpenEditZoneForm()
        {
            if (SelectedZone == null) return;

            var editViewModel = new EditStorageZoneFormViewModel(_modalNavigation, _updateDataService)
            {
                ZoneCode = SelectedZone.Zone_code,
                ZoneName = SelectedZone.Zone_name
            };

            _modalNavigation.ShowModal(250, 600, editViewModel);
        }

        private void OpenDeleteZoneForm()
        {
            if (SelectedZone == null) return;

            var deleteViewModel = new DeleteFormViewModel(_modalNavigation, _deleteDataService)
            {
                ZoneToDelete = SelectedZone,
                Message = "Ви впевнені, що хочете видалити цю складську зону?"
            };

            _modalNavigation.ShowModal(200, 300, deleteViewModel);
        }

        private async void OnModalClosed(object sender, EventArgs e)
        {
            await LoadZonesAsync();
        }
    }
}
