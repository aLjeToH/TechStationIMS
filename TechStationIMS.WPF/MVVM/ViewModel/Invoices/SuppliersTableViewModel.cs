using System.Collections.ObjectModel;
using System.Windows.Input;
using TechStationIMS.WPF.Core;
using TechStationIMS.WPF.MVVM.Model;
using TechStationIMS.WPF.MVVM.ViewModel.Modal;
using TechStationIMS.WPF.Services;

namespace TechStationIMS.WPF.MVVM.ViewModel.Invoices
{
    public class SuppliersTableViewModel : Core.ViewModel
    {
        private readonly IModalNavigationService _modalNavigation;
        private readonly ILoadDataService _loadDataService;
        private readonly IFilterService _filterService;
        private readonly IUpdateDataService _updateDataService;
        private readonly IDeleteDataService _deleteDataService;
        private ObservableCollection<Supplier> _suppliers = new ObservableCollection<Supplier>();
        private ObservableCollection<Supplier> _suppliersStore = new ObservableCollection<Supplier>();
        private string _filter;
        private bool _isEmpty;
        private Supplier _selectedSupplier;
        public bool IsEmpty
        {
            get => _isEmpty;
            set
            {
                _isEmpty = value;
                OnPropertyChanged(nameof(IsEmpty));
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
                _ = FilterSuppliersAsync();
            }
        }
        public Supplier SelectedSupplier
        {
            get => _selectedSupplier;
            set
            {
                _selectedSupplier = value;
                OnPropertyChanged(nameof(SelectedSupplier));
                CommandManager.InvalidateRequerySuggested();
            }
        }

        // Command to open the Add Supplier Form
        public RelayCommand OpenAddSupplierFormCommand { get; set; }
        // Command to open the Edit Supplier Form
        public RelayCommand OpenEditSupplierFormCommand { get; set; }
        // Command to open the Delete Supplier Form
        public RelayCommand OpenDeleteSupplierFormCommand { get; set; }
        // Command to clear filter textbox
        public RelayCommand ClearFilterCommand { get; set; }

        public SuppliersTableViewModel(ILoadDataService loadDataService,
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

            OpenAddSupplierFormCommand = new RelayCommand(o => _modalNavigation.ShowModal<AddSupplierFormViewModel>(300, 600), o => true);
            OpenEditSupplierFormCommand = new RelayCommand(o => OpenEditSupplierForm(), o => SelectedSupplier != null);
            OpenDeleteSupplierFormCommand = new RelayCommand(o => OpenDeleteSupplierForm(), o => SelectedSupplier != null);
            ClearFilterCommand = new RelayCommand(o => Filter = null, o => Filter != null);

            _ = LoadSuppliersAsync();
        }

        private async Task LoadSuppliersAsync()
        {
            var brandsList = await _loadDataService.GetSuppliersAsync();
            Suppliers = new ObservableCollection<Supplier>(brandsList);
            _suppliersStore = Suppliers;

            IsEmpty = !Suppliers.Any();
        }

        private async Task FilterSuppliersAsync()
        {
            var filteredSuppliers = await Task.Run(() => _suppliersStore.AsEnumerable());

            filteredSuppliers = await Task.Run(() => _filterService.ApplySuppliersFilter(filteredSuppliers, Filter));

            Suppliers = new ObservableCollection<Supplier>(filteredSuppliers);

            IsEmpty = !Suppliers.Any();
        }

        private void OpenEditSupplierForm()
        {
            if (SelectedSupplier == null) return;

            var editViewModel = new EditSupplierFormViewModel(_modalNavigation, _updateDataService)
            {
                SupplierCode = SelectedSupplier.Supplier_code,
                SupplierName = SelectedSupplier.Supplier_name,
                SupplierPhoneNumber = SelectedSupplier.Supplier_phone_number
            };

            _modalNavigation.ShowModal(300, 600, editViewModel);
        }

        private void OpenDeleteSupplierForm()
        {
            if (SelectedSupplier == null) return;

            var deleteViewModel = new DeleteFormViewModel(_modalNavigation, _deleteDataService)
            {
                SupplierToDelete = SelectedSupplier,
                Message = "Ви впевнені, що хочете видалити цього постачальника?"
            };

            _modalNavigation.ShowModal(200, 300, deleteViewModel);
        }

        private async void OnModalClosed(object sender, EventArgs e)
        {
            await LoadSuppliersAsync();
        }
    }
}
