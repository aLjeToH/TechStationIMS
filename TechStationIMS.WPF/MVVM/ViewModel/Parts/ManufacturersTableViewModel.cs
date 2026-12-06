using System.Collections.ObjectModel;
using System.Windows.Input;
using TechStationIMS.WPF.Core;
using TechStationIMS.WPF.MVVM.Model;
using TechStationIMS.WPF.MVVM.ViewModel.Modal;
using TechStationIMS.WPF.Services;

namespace TechStationIMS.WPF.MVVM.ViewModel.Parts
{
    public class ManufacturersTableViewModel : Core.ViewModel
    {
        private readonly IModalNavigationService _modalNavigation;
        private readonly ILoadDataService _loadDataService;
        private readonly IFilterService _filterService;
        private readonly IUpdateDataService _updateDataService;
        private readonly IDeleteDataService _deleteDataService;
        private ObservableCollection<Part_manufacturer> _manufacturers = new ObservableCollection<Part_manufacturer>();
        private ObservableCollection<Part_manufacturer> _manufacturersStore = new ObservableCollection<Part_manufacturer>();
        private string _filter;
        private bool _isEmpty;
        private Part_manufacturer _selectedManufacturer;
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
        public bool IsEmpty
        {
            get => _isEmpty;
            set
            {
                _isEmpty = value;
                OnPropertyChanged(nameof(IsEmpty));
            }
        }
        public ObservableCollection<Part_manufacturer> Manufacturers
        {
            get => _manufacturers;
            set
            {
                _manufacturers = value;
                OnPropertyChanged(nameof(Manufacturers));
            }
        }
        public string? Filter
        {
            get => _filter;
            set
            {
                _filter = value;
                OnPropertyChanged(nameof(Filter));
                _ = FilterManufacturersAsync();
            }
        }
        public Part_manufacturer SelectedManufacturer
        {
            get => _selectedManufacturer;
            set
            {
                _selectedManufacturer = value;
                OnPropertyChanged(nameof(SelectedManufacturer));
                CommandManager.InvalidateRequerySuggested();
            }
        }

        // Command to open the Add Manufacturer Form
        public RelayCommand OpenAddManufacturerFormCommand { get; set; }
        // Command to open the Edit Manufacturer Form
        public RelayCommand OpenEditManufacturerFormCommand { get; set; }
        // Command to open the Delete Manufacturer Form
        public RelayCommand OpenDeleteManufacturerFormCommand { get; set; }
        // Command to filter
        public RelayCommand FilterManufacturersCommand { get; set; }
        // Command to clear filter textbox
        public RelayCommand ClearFilterCommand { get; set; }

        public ManufacturersTableViewModel (ILoadDataService loadDataService,
                                            IFilterService filterService,
                                            IModalNavigationService modalNavigation,
                                            ICodeByNameService codeByNameService,
                                            IUpdateDataService updateDataService,
                                            IDeleteDataService deleteDataService)
        {
            _modalNavigation = modalNavigation;
            _loadDataService = loadDataService;
            _filterService = filterService;
            _updateDataService = updateDataService;
            _deleteDataService = deleteDataService;

            _modalNavigation.ModalClosed += OnModalClosed;
            Mediator.Instance.UserAuthenticated += OnUserAuthenticated;

            OpenAddManufacturerFormCommand = new RelayCommand(o => _modalNavigation.ShowModal<AddManufacturerFormViewModel>(370, 650), o => true);
            FilterManufacturersCommand = new RelayCommand(o => FilterManufacturersAsync(), o => true);
            OpenEditManufacturerFormCommand = new RelayCommand(o => OpenEditManufacturerForm(), o => SelectedManufacturer != null);
            OpenDeleteManufacturerFormCommand = new RelayCommand(o => OpenDeleteManufacturerForm(), o => SelectedManufacturer != null);
            ClearFilterCommand = new RelayCommand(o => Filter = null, o => Filter != null);

            _ = LoadManufacturersAsync();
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

        private async Task LoadManufacturersAsync()
        {
            var manufacturersList = await _loadDataService.GetPartManufacturersAsync();
            Manufacturers = new ObservableCollection<Part_manufacturer>(manufacturersList);
            _manufacturersStore = Manufacturers;

            IsEmpty = !Manufacturers.Any();
        }

        private async Task FilterManufacturersAsync()
        {
            var filteredManufacturers = await Task.Run(() => _manufacturersStore.AsEnumerable());

            filteredManufacturers = await Task.Run(() => _filterService.ApplyManufacturersFilter(filteredManufacturers, Filter));

            Manufacturers = new ObservableCollection<Part_manufacturer>(filteredManufacturers);

            IsEmpty = !Manufacturers.Any();
        }

        private void OpenEditManufacturerForm()
        {
            if (SelectedManufacturer == null) return;

            var editViewModel = new EditManufacturerFormViewModel(_modalNavigation, _updateDataService)
            {
                ManufacturerCode = SelectedManufacturer.Manufacturer_code,
                ManufacturerName = SelectedManufacturer.Manufacturer_name,
                Country = SelectedManufacturer.Country,
                Website = SelectedManufacturer.Website,
                Email = SelectedManufacturer.Email
            };

            _modalNavigation.ShowModal(370, 650, editViewModel);
        }

        private void OpenDeleteManufacturerForm()
        {
            if (SelectedManufacturer == null) return;

            var deleteViewModel = new DeleteFormViewModel(_modalNavigation, _deleteDataService)
            {
                ManufacturerToDelete = SelectedManufacturer,
                Message = "Ви впевнені, що хочете видалити цього виробника?"
            };

            _modalNavigation.ShowModal(200, 300, deleteViewModel);
        }

        private async void OnModalClosed(object sender, EventArgs e)
        {
            await LoadManufacturersAsync();
        }
    }
}
