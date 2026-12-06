using TechStationIMS.WPF.Core;
using TechStationIMS.WPF.MVVM.ViewModel.Parts;
using TechStationIMS.WPF.Services;

namespace TechStationIMS.WPF.MVVM.ViewModel.Warehouse
{
    public class WarehouseInfoViewModel : Core.ViewModel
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
        private bool _isButtonsVisible;
        public bool IsButtonsVisible
        {
            get => _isButtonsVisible;
            set
            {
                _isButtonsVisible = value;
                OnPropertyChanged(nameof(IsButtonsVisible));
            }
        }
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
        public RelayCommand SelectWarehouseStockTabCommand { get; }
        public RelayCommand SelectWarehouseCellsTabCommand { get; }
        public RelayCommand SelectWarehouseZonesTabCommand { get; }
        public RelayCommand SelectPartBatchesTabCommand { get; }
        public RelayCommand SelectPartDeliveryTabCommand { get; }
        public RelayCommand SelectPartMovementTableTabCommand { get; }

        public WarehouseInfoViewModel(ITableNavigationService tableNavigation)
        {
            _tableNavigation = tableNavigation;

            // Commands to open the Tables
            SelectWarehouseStockTabCommand = new RelayCommand(o => CurrentTab = "WarehouseStockTable", o => true);
            SelectWarehouseCellsTabCommand = new RelayCommand(o => CurrentTab = "WarehouseCellsTable", o => true);
            SelectWarehouseZonesTabCommand = new RelayCommand(o => CurrentTab = "WarehouseZonesTable", o => true);
            SelectPartBatchesTabCommand = new RelayCommand(o => CurrentTab = "PartBatchesTable", o => true);
            SelectPartMovementTableTabCommand = new RelayCommand(o => CurrentTab = "PartMovementTable", o => true);

            Mediator.Instance.WarehouseButtonChanged += OnTabButtonChanged;
            Mediator.Instance.WarehouseTabButtonChanged += OnTabButtonChanged;
            Mediator.Instance.UserAuthenticated += OnUserAuthenticated;

            CurrentTab = "WarehouseStockTable";
        }

        private void OnUserAuthenticated(string login)
        {
            if (login == "mechanic")
            {
                IsButtonsVisible = false;
            }
            if (login == "operator")
            {
                IsButtonsVisible = true;
            }
            if (login == "manager")
            {
                IsButtonsVisible = false;
            }
            if (login == "admin")
            {

                IsButtonsVisible = true;
            }
        }

        private void NavigateToTable(string tabName)
        {
            switch (tabName)
            {
                case "WarehouseStockTable":
                    _tableNavigation.NavigateTo<PartStorageStockTableViewModel>();
                    break;
                case "WarehouseCellsTable":
                    _tableNavigation.NavigateTo<StorageCellsTableViewModel>();
                    break;
                case "WarehouseZonesTable":
                    _tableNavigation.NavigateTo<StorageZonesTableViewModel>();
                    break;
                case "PartBatchesTable":
                    _tableNavigation.NavigateTo<PartBatchesTableViewModel>();
                    break;
                case "PartMovementTable":
                    _tableNavigation.NavigateTo<PartMovementTableViewModel>();
                    break;
            }
        }

        private void OnTabButtonChanged(string button)
        {
            CurrentTab = button;
        }
    }
}
