using System.Collections.ObjectModel;
using System.Windows.Input;
using TechStationIMS.WPF.Core;
using TechStationIMS.WPF.MVVM.Model;
using TechStationIMS.WPF.MVVM.ViewModel.Modal;
using TechStationIMS.WPF.Services;

namespace TechStationIMS.WPF.MVVM.ViewModel.Warehouse
{
    public class PartBatchesTableViewModel : Core.ViewModel
    {
        private readonly IModalNavigationService _modalNavigation;
        private readonly ILoadDataService _loadDataService;
        private readonly IFilterService _filterService;
        private readonly IWarehouseStockMovementService _warehouseStockMovementService;
        private ObservableCollection<Part_batch> _batches = new ObservableCollection<Part_batch>();
        private ObservableCollection<Part_batch> _batchesStore = new ObservableCollection<Part_batch>();
        private DateTime? _selectedSingleDate;
        private DateTime? _selectedStartDate;
        private DateTime? _selectedFinishDate;
        private string _filterErrorMessage;
        private string _filter;
        private bool _isEmpty;
        private bool _isFilterPanelVisible;
        private double _filterPanelWidth;
        private Part_batch _selectedBatch;
        private bool _isUnallocatedBatchNonZero;
        private bool _isUnallocatedBatchZero;
        private bool _isCurrentBatchNonZero;
        private bool _isCurrentBatchZero;
        public bool IsUnallocatedBatchNonZero
        {
            get => _isUnallocatedBatchNonZero;
            set
            {
                if (_isUnallocatedBatchZero && value)
                {
                    _isUnallocatedBatchZero = false;
                }
                _isUnallocatedBatchNonZero = value;
                OnPropertyChanged();
            }
        }
        public bool IsUnallocatedBatchZero
        {
            get => _isUnallocatedBatchZero;
            set
            {
                if (_isUnallocatedBatchNonZero && value)
                {
                    _isUnallocatedBatchNonZero = false;
                }
                _isUnallocatedBatchZero = value;
                OnPropertyChanged();
            }
        }
        public bool IsCurrentBatchNonZero
        {
            get => _isCurrentBatchNonZero;
            set
            {
                if (_isCurrentBatchZero && value)
                {
                    _isCurrentBatchZero = false;
                }
                _isCurrentBatchNonZero = value;
                OnPropertyChanged();
            }
        }
        public bool IsCurrentBatchZero
        {
            get => _isCurrentBatchZero;
            set
            {
                if (_isCurrentBatchNonZero && value)
                {
                    _isCurrentBatchNonZero = false;
                }
                _isCurrentBatchZero = value;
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
        public ObservableCollection<Part_batch> Batches
        {
            get => _batches;
            set
            {
                _batches = value;
                OnPropertyChanged(nameof(Batches));
            }
        }
        public string? Filter
        {
            get => _filter;
            set
            {
                _filter = value;
                OnPropertyChanged(nameof(Filter));
                _ = FilterBatchesAsync();
            }
        }
        public Part_batch SelectedBatch
        {
            get => _selectedBatch;
            set
            {
                _selectedBatch = value;
                OnPropertyChanged(nameof(SelectedBatch));
                CommandManager.InvalidateRequerySuggested();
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
        public RelayCommand FilterBatchesCommand { get; set; }
        // Command to cancel multiple filter
        public RelayCommand CancelFilterBatchesCommand { get; set; }
        // Command to clear filter textbox
        public RelayCommand ClearFilterCommand { get; set; }
        public RelayCommand ClearSingleDateCommand { get; set; }
        public RelayCommand ClearStartDateCommand { get; set; }
        public RelayCommand ClearFinishDateCommand { get; set; }
        // Command to open move batch modal
        public RelayCommand OpenMoveBatchFormCommand { get; set; }
        // Command to open move batch modal
        public RelayCommand OpenMoveBatchToAllFormCommand { get; set; }
        // Command to auto move batch
        public RelayCommand AutoMoveBatchCommand { get; set; }
        // Command to invoice batch
        public RelayCommand ViewInvoiceCommand { get; set; }

        public PartBatchesTableViewModel(ILoadDataService loadDataService,
                                         IFilterService filterService,
                                         IModalNavigationService modalNavigation,
                                         IWarehouseStockMovementService warehouseStockMovementService)
        {
            _modalNavigation = modalNavigation;
            _loadDataService = loadDataService;
            _filterService = filterService;
            _warehouseStockMovementService = warehouseStockMovementService;

            _modalNavigation.ModalClosed += OnModalClosed;

            ToggleFilterPanelCommand = new RelayCommand(o => ToggleFilterPanel(), o => true);
            FilterBatchesCommand = new RelayCommand(o => FilterBatchesAsync(), o => true);
            CancelFilterBatchesCommand = new RelayCommand(o => CancelFilterBatchesAsync(), o => true);
            ClearFilterCommand = new RelayCommand(o => Filter = null, o => Filter != null);
            ClearSingleDateCommand = new RelayCommand(o => SelectedSingleDate = null, o => SelectedSingleDate != null);
            ClearStartDateCommand = new RelayCommand(o => SelectedStartDate = null, o => SelectedStartDate != null);
            ClearFinishDateCommand = new RelayCommand(o => SelectedFinishDate = null, o => SelectedFinishDate != null);
            OpenMoveBatchFormCommand = new RelayCommand(o => OpenMoveBatchFormAsync(), o => SelectedBatch != null && SelectedBatch.Unallocated_batch_quantity > 0);
            OpenMoveBatchToAllFormCommand = new RelayCommand(o => OpenMoveBatchToAllForm(), o => SelectedBatch != null && SelectedBatch.Unallocated_batch_quantity > 0);
            AutoMoveBatchCommand = new RelayCommand(async o => await AutoMoveBatchesAsync(), o => Batches.Any(b => b.Unallocated_batch_quantity > 0));
            ViewInvoiceCommand = new RelayCommand(o => ViewInvoice(), o => SelectedBatch != null);

            _ = LoadBatchesAsync();
        }

        private async Task LoadBatchesAsync()
        {
            var batchesList = await _loadDataService.GetPartBatchesAsync();
            Batches = new ObservableCollection<Part_batch>(batchesList);
            _batchesStore = Batches;

            IsEmpty = !Batches.Any();
        }

        private async Task LoadFiltersAsync()
        {
            IsUnallocatedBatchNonZero = false;
            IsUnallocatedBatchZero = false;
            IsCurrentBatchNonZero = false;
            IsCurrentBatchZero = false;
            SelectedSingleDate = null;
            SelectedStartDate = null;
            SelectedFinishDate = null;
        }

        private async Task FilterBatchesAsync()
        {
            if (SelectedSingleDate != null && (SelectedStartDate != null || SelectedFinishDate != null))
            {
                FilterErrorMessage = "Введіть точну дату АБО проміжок дат!"; return;
            }
            else if (SelectedStartDate != null && SelectedFinishDate != null && SelectedStartDate >= SelectedFinishDate)
            {
                FilterErrorMessage = "Неможливий проміжок дат!"; return;
            }
            else if (SelectedSingleDate != null && SelectedStartDate == null && SelectedFinishDate == null)
            {
                FilterErrorMessage = null;

                var filteredBatches = await Task.Run(() => _batchesStore.AsEnumerable());

                filteredBatches = await Task.Run(() => _filterService.ApplyBatchesFilter(filteredBatches, Filter));
                filteredBatches = await Task.Run(() => _filterService.ApplyBatchesFilter(filteredBatches, SelectedSingleDate));

                if (IsUnallocatedBatchNonZero)
                    filteredBatches = filteredBatches.Where(b => b.Unallocated_batch_quantity > 0);
                else if (IsUnallocatedBatchZero)
                    filteredBatches = filteredBatches.Where(b => b.Unallocated_batch_quantity == 0);

                if (IsCurrentBatchNonZero)
                    filteredBatches = filteredBatches.Where(b => b.Current_batch_quantity > 0);
                else if (IsCurrentBatchZero)
                    filteredBatches = filteredBatches.Where(b => b.Current_batch_quantity == 0);

                Batches = new ObservableCollection<Part_batch>(filteredBatches);

                IsEmpty = !Batches.Any();
            }
            else if (SelectedSingleDate == null && SelectedStartDate != null && SelectedFinishDate != null)
            {
                FilterErrorMessage = null;

                var filteredBatches = await Task.Run(() => _batchesStore.AsEnumerable());

                filteredBatches = await Task.Run(() => _filterService.ApplyBatchesFilter(filteredBatches, Filter));
                filteredBatches = await Task.Run(() => _filterService.ApplyBatchesFilter(filteredBatches, SelectedStartDate, SelectedFinishDate));

                if (IsUnallocatedBatchNonZero)
                    filteredBatches = filteredBatches.Where(b => b.Unallocated_batch_quantity > 0);
                else if (IsUnallocatedBatchZero)
                    filteredBatches = filteredBatches.Where(b => b.Unallocated_batch_quantity == 0);

                if (IsCurrentBatchNonZero)
                    filteredBatches = filteredBatches.Where(b => b.Current_batch_quantity > 0);
                else if (IsCurrentBatchZero)
                    filteredBatches = filteredBatches.Where(b => b.Current_batch_quantity == 0);

                Batches = new ObservableCollection<Part_batch>(filteredBatches);

                IsEmpty = !Batches.Any();
            }
            else if (SelectedSingleDate == null && SelectedStartDate != null && SelectedFinishDate == null)
            {
                FilterErrorMessage = null;

                var filteredBatches = await Task.Run(() => _batchesStore.AsEnumerable());

                filteredBatches = await Task.Run(() => _filterService.ApplyBatchesFilter(filteredBatches, Filter));
                filteredBatches = await Task.Run(() => _filterService.ApplyBatchesFilter(filteredBatches, SelectedStartDate, SelectedFinishDate, isStartOnly: true));

                if (IsUnallocatedBatchNonZero)
                    filteredBatches = filteredBatches.Where(b => b.Unallocated_batch_quantity > 0);
                else if (IsUnallocatedBatchZero)
                    filteredBatches = filteredBatches.Where(b => b.Unallocated_batch_quantity == 0);

                if (IsCurrentBatchNonZero)
                    filteredBatches = filteredBatches.Where(b => b.Current_batch_quantity > 0);
                else if (IsCurrentBatchZero)
                    filteredBatches = filteredBatches.Where(b => b.Current_batch_quantity == 0);

                Batches = new ObservableCollection<Part_batch>(filteredBatches);

                IsEmpty = !Batches.Any();
            }
            else if (SelectedSingleDate == null && SelectedStartDate == null && SelectedFinishDate != null)
            {
                FilterErrorMessage = null;

                var filteredBatches = await Task.Run(() => _batchesStore.AsEnumerable());

                filteredBatches = await Task.Run(() => _filterService.ApplyBatchesFilter(filteredBatches, Filter));
                filteredBatches = await Task.Run(() => _filterService.ApplyBatchesFilter(filteredBatches, SelectedStartDate, SelectedFinishDate, isEndOnly: true));

                if (IsUnallocatedBatchNonZero)
                    filteredBatches = filteredBatches.Where(b => b.Unallocated_batch_quantity > 0);
                else if (IsUnallocatedBatchZero)
                    filteredBatches = filteredBatches.Where(b => b.Unallocated_batch_quantity == 0);

                if (IsCurrentBatchNonZero)
                    filteredBatches = filteredBatches.Where(b => b.Current_batch_quantity > 0);
                else if (IsCurrentBatchZero)
                    filteredBatches = filteredBatches.Where(b => b.Current_batch_quantity == 0);

                Batches = new ObservableCollection<Part_batch>(filteredBatches);

                IsEmpty = !Batches.Any();
            }
            else
            {
                FilterErrorMessage = null;

                var filteredBatches = await Task.Run(() => _batchesStore.AsEnumerable());

                filteredBatches = await Task.Run(() => _filterService.ApplyBatchesFilter(filteredBatches, Filter));

                if (IsUnallocatedBatchNonZero)
                    filteredBatches = filteredBatches.Where(b => b.Unallocated_batch_quantity > 0);
                else if (IsUnallocatedBatchZero)
                    filteredBatches = filteredBatches.Where(b => b.Unallocated_batch_quantity == 0);

                if (IsCurrentBatchNonZero)
                    filteredBatches = filteredBatches.Where(b => b.Current_batch_quantity > 0);
                else if (IsCurrentBatchZero)
                    filteredBatches = filteredBatches.Where(b => b.Current_batch_quantity == 0);

                Batches = new ObservableCollection<Part_batch>(filteredBatches);

                IsEmpty = !Batches.Any();
            }
        }

        private async Task CancelFilterBatchesAsync()
        {
            await LoadFiltersAsync();
            await FilterBatchesAsync();
        }

        private async Task OpenMoveBatchFormAsync()
        {
            if (SelectedBatch == null) return;
            var moveViewModel = new MoveBatchFormViewModel(_modalNavigation, _loadDataService, _warehouseStockMovementService)
            {
                BatchCode = SelectedBatch.Batch_code,
                ZoneCode = await _loadDataService.GetStorageZoneCodeByPartAsync(SelectedBatch.Part_code)
            };

            _modalNavigation.ShowModal(280, 600, moveViewModel);
        }

        private void OpenMoveBatchToAllForm()
        {
            if (SelectedBatch == null) return;
            var moveViewModel = new MoveBatchToAllFormViewModel(_modalNavigation, _loadDataService, _warehouseStockMovementService)
            {
                BatchCode = SelectedBatch.Batch_code
            };

            _modalNavigation.ShowModal(280, 600, moveViewModel);
        }

        private async Task AutoMoveBatchesAsync()
        {
            var autoMoveViewModel = new AutoMoveBatchFormViewModel(_modalNavigation, _loadDataService, _warehouseStockMovementService)
            {
                BatchesStore = Batches
            };

            _modalNavigation.ShowModal(300, 420, autoMoveViewModel);

            await LoadBatchesAsync();
            Mediator.Instance.NotifyStorageCellsUpdated();
        }

        private void ViewInvoice()
        {
            Mediator.Instance.ChangeSelectedPartBatch(SelectedBatch.Invoice_code);
            Mediator.Instance.ChangeMenuButton("Invoices");
            Mediator.Instance.InvoicesWarehouseChangeTabButton("InvoicesTable", "PartBatchesTable");
        }

        private async void OnModalClosed(object sender, EventArgs e)
        {
            await LoadBatchesAsync();
            await FilterBatchesAsync();
        }

        private void ToggleFilterPanel()
        {
            IsFilterPanelVisible = !IsFilterPanelVisible;
        }
    }
}
