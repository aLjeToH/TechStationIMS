using Microsoft.IdentityModel.Tokens;
using System.Collections.ObjectModel;
using System.Windows.Input;
using TechStationIMS.WPF.Core;
using TechStationIMS.WPF.MVVM.Model;
using TechStationIMS.WPF.MVVM.ViewModel.Modal;
using TechStationIMS.WPF.Services;

namespace TechStationIMS.WPF.MVVM.ViewModel.Invoices
{
    public class InvoicesTableViewModel : Core.ViewModel
    {
        private readonly IModalNavigationService _modalNavigation;
        private readonly ILoadDataService _loadDataService;
        private readonly IFilterService _filterService;
        private readonly IDeleteDataService _deleteDataService;
        private ObservableCollection<Invoice> _invoices = new ObservableCollection<Invoice>();
        private ObservableCollection<Invoice> _invoicesStore = new ObservableCollection<Invoice>();
        private ObservableCollection<Supplier> _suppliers = new ObservableCollection<Supplier>();
        private string _filter;
        private bool _isEmpty;
        private bool _isFilterPanelVisible;
        private double _filterPanelWidth;
        private Invoice _selectedInvoice;
        private DateTime? _selectedSingleDate;
        private DateTime? _selectedStartDate;
        private DateTime? _selectedFinishDate;
        private string _filterErrorMessage;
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
        public ObservableCollection<Invoice> Invoices
        {
            get => _invoices;
            set
            {
                _invoices = value;
                OnPropertyChanged(nameof(Invoices));
            }
        }
        public ObservableCollection<Supplier> Suppliers
        {
            get => _suppliers;
            set
            {
                _suppliers = value;
                OnPropertyChanged(nameof(Suppliers));
            }
        }
        public string? Filter
        {
            get => _filter;
            set
            {
                _filter = value;
                OnPropertyChanged(nameof(Filter));
                _ = FilterInvoicesAsync();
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
        public Invoice? SelectedInvoice
        {
            get => _selectedInvoice;
            set
            {
                _selectedInvoice = value;
                OnPropertyChanged(nameof(SelectedInvoice));
                CommandManager.InvalidateRequerySuggested();
            }
        }
        // Command to open add invoice form
        public RelayCommand OpenAddInvoiceFormCommand { get; set; }
        // Command to delete selected invoice
        public RelayCommand DeleteInvoiceCommand { get; set; }
        // Command to toggle filter panel visibility
        public RelayCommand ToggleFilterPanelCommand { get; set; }
        // Command to multiple filter
        public RelayCommand FilterInvoicesCommand { get; set; }
        // Command to cancel multiple filter
        public RelayCommand CancelFilterInvoicesCommand { get; set; }
        // Command to clear filter textbox
        public RelayCommand ClearFilterCommand { get; set; }
        // Command to clear date textbox
        public RelayCommand ClearSingleDateCommand { get; set; }
        public RelayCommand ClearStartDateCommand { get; set; }
        public RelayCommand ClearFinishDateCommand { get; set; }

        public InvoicesTableViewModel(ILoadDataService loadDataService,
                                      IFilterService filterService,
                                      IModalNavigationService modalNavigation,
                                      IDeleteDataService deleteDataService)
        {
            _modalNavigation = modalNavigation;
            _loadDataService = loadDataService;
            _filterService = filterService;
            _deleteDataService = deleteDataService;

            _modalNavigation.ModalClosed += OnModalClosed;
            Mediator.Instance.SelectedBatchChanged += OnSelectedChanged;
            Mediator.Instance.UserAuthenticated += OnUserAuthenticated;

            OpenAddInvoiceFormCommand = new RelayCommand(o => _modalNavigation.ShowModal<AddInvoiceFormViewModel>(600, 800), o => true);
            DeleteInvoiceCommand = new RelayCommand(o => DeleteInvoice(), o => SelectedInvoice != null);
            ToggleFilterPanelCommand = new RelayCommand(o => ToggleFilterPanel(), o => true);
            FilterInvoicesCommand = new RelayCommand(o => FilterInvoicesAsync(), o => true);
            CancelFilterInvoicesCommand = new RelayCommand(o => CancelFilterPartsAsync(), o => true);
            ClearFilterCommand = new RelayCommand(o => ClearFilter(), o => !Filter.IsNullOrEmpty());
            ClearSingleDateCommand = new RelayCommand(o => SelectedSingleDate = null, o => SelectedSingleDate != null);
            ClearStartDateCommand = new RelayCommand(o => SelectedStartDate = null, o => SelectedStartDate != null);
            ClearFinishDateCommand = new RelayCommand(o => SelectedFinishDate = null, o => SelectedFinishDate != null);

            _ = LoadInvoicesAsync();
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

        private void OnSelectedChanged(string invoiceCode)
        {
            Filter = invoiceCode;
        }

        private async Task LoadInvoicesAsync()
        {
            var invoicesList = await _loadDataService.GetInvoicesAsync();
            Invoices = new ObservableCollection<Invoice>(invoicesList);
            _invoicesStore = Invoices;

            IsEmpty = !Invoices.Any();
        }

        private async Task LoadFiltersAsync()
        {
            var suppliersList = await _loadDataService.GetSuppliersAsync();
            Suppliers = new ObservableCollection<Supplier>(suppliersList);
            SelectedSingleDate = null;
            SelectedStartDate = null;
            SelectedFinishDate = null;
        }

        private void DeleteInvoice()
        {
            if (SelectedInvoice == null) return;

            var deleteViewModel = new DeleteFormViewModel(_modalNavigation, _deleteDataService)
            {
                InvoiceToDelete = SelectedInvoice,
                Message = "Ви впевнені, що хочете видалити цю накладну?"
            };

            _modalNavigation.ShowModal(200, 300, deleteViewModel);
        }

        private async Task FilterInvoicesAsync()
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

                var filteredInvoices = await Task.Run(() => _invoicesStore.AsEnumerable());

                filteredInvoices = await Task.Run(() => _filterService.ApplyInvoicesFilter(filteredInvoices, Filter));
                filteredInvoices = await Task.Run(() => _filterService.ApplyInvoicesFilter(filteredInvoices, SelectedSingleDate));
                filteredInvoices = await Task.Run(() => _filterService.ApplyInvoicesFilter(filteredInvoices, Suppliers));

                Invoices = new ObservableCollection<Invoice>(filteredInvoices);

                IsEmpty = !Invoices.Any();
            }
            else if (SelectedSingleDate == null && SelectedStartDate != null && SelectedFinishDate != null)
            {
                FilterErrorMessage = null;

                var filteredInvoices = await Task.Run(() => _invoicesStore.AsEnumerable());

                filteredInvoices = await Task.Run(() => _filterService.ApplyInvoicesFilter(filteredInvoices, Filter));
                filteredInvoices = await Task.Run(() => _filterService.ApplyInvoicesFilter(filteredInvoices, SelectedStartDate, SelectedFinishDate));
                filteredInvoices = await Task.Run(() => _filterService.ApplyInvoicesFilter(filteredInvoices, Suppliers));

                Invoices = new ObservableCollection<Invoice>(filteredInvoices);

                IsEmpty = !Invoices.Any();
            }
            else if (SelectedSingleDate == null && SelectedStartDate != null && SelectedFinishDate == null)
            {
                FilterErrorMessage = null;

                var filteredInvoices = await Task.Run(() => _invoicesStore.AsEnumerable());

                filteredInvoices = await Task.Run(() => _filterService.ApplyInvoicesFilter(filteredInvoices, Filter));
                filteredInvoices = await Task.Run(() => _filterService.ApplyInvoicesFilter(filteredInvoices, SelectedStartDate, SelectedFinishDate, isStartOnly: true));
                filteredInvoices = await Task.Run(() => _filterService.ApplyInvoicesFilter(filteredInvoices, Suppliers));

                Invoices = new ObservableCollection<Invoice>(filteredInvoices);

                IsEmpty = !Invoices.Any();
            }
            else if (SelectedSingleDate == null && SelectedStartDate == null && SelectedFinishDate != null)
            {
                FilterErrorMessage = null;

                var filteredInvoices = await Task.Run(() => _invoicesStore.AsEnumerable());

                filteredInvoices = await Task.Run(() => _filterService.ApplyInvoicesFilter(filteredInvoices, Filter));
                filteredInvoices = await Task.Run(() => _filterService.ApplyInvoicesFilter(filteredInvoices, SelectedStartDate, SelectedFinishDate, isEndOnly: true));
                filteredInvoices = await Task.Run(() => _filterService.ApplyInvoicesFilter(filteredInvoices, Suppliers));

                Invoices = new ObservableCollection<Invoice>(filteredInvoices);

                IsEmpty = !Invoices.Any();
            }
            else
            {
                FilterErrorMessage = null;

                var filteredInvoices = await Task.Run(() => _invoicesStore.AsEnumerable());

                filteredInvoices = await Task.Run(() => _filterService.ApplyInvoicesFilter(filteredInvoices, Filter));
                filteredInvoices = await Task.Run(() => _filterService.ApplyInvoicesFilter(filteredInvoices, Suppliers));

                Invoices = new ObservableCollection<Invoice>(filteredInvoices);

                IsEmpty = !Invoices.Any();
            }
        }

        private async Task CancelFilterPartsAsync()
        {
            await LoadFiltersAsync();
            SelectedSingleDate = null;
            SelectedStartDate = null;
            SelectedFinishDate = null;
            await FilterInvoicesAsync();
        }

        private async void OnModalClosed(object sender, EventArgs e)
        {
            await LoadInvoicesAsync();
            await FilterInvoicesAsync();
        }

        private void ToggleFilterPanel()
        {
            IsFilterPanelVisible = !IsFilterPanelVisible;
        }

        private void ClearFilter()
        {
            Filter = null;
        }
    }
}
