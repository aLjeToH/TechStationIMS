using System.Collections.ObjectModel;
using System.Windows.Input;
using TechStationIMS.WPF.Core;
using TechStationIMS.WPF.MVVM.Model;
using TechStationIMS.WPF.MVVM.ViewModel.Modal;
using TechStationIMS.WPF.Services;

namespace TechStationIMS.WPF.MVVM.ViewModel.Parts
{
    public class BrandsTableViewModel : Core.ViewModel
    {
        private readonly IModalNavigationService _modalNavigation;
        private readonly ILoadDataService _loadDataService;
        private readonly IFilterService _filterService;
        private readonly IUpdateDataService _updateDataService;
        private readonly IDeleteDataService _deleteDataService;
        private ObservableCollection<Car_brand> _brands = new ObservableCollection<Car_brand>();
        private ObservableCollection<Car_brand> _brandsStore = new ObservableCollection<Car_brand>();
        private string _filter;
        private bool _isEmpty;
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
        private Car_brand _selectedBrand;
        public bool IsEmpty
        {
            get => _isEmpty;
            set
            {
                _isEmpty = value;
                OnPropertyChanged(nameof(IsEmpty));
            }
        }
        public ObservableCollection<Car_brand> Brands
        {
            get => _brands;
            set
            {
                _brands = value;
                OnPropertyChanged(nameof(Brands));
            }
        }
        public string? Filter
        {
            get => _filter;
            set
            {
                _filter = value;
                OnPropertyChanged(nameof(Filter));
                _ = FilterBrandsAsync();
            }
        }
        public Car_brand SelectedBrand
        {
            get => _selectedBrand;
            set
            {
                _selectedBrand = value;
                OnPropertyChanged(nameof(SelectedBrand));
                CommandManager.InvalidateRequerySuggested();
            }
        }

        // Command to open the Add Brand Form
        public RelayCommand OpenAddBrandFormCommand { get; set; }
        // Command to open the Edit Brand Form
        public RelayCommand OpenEditBrandFormCommand { get; set; }
        // Command to open the Delete Brand Form
        public RelayCommand OpenDeleteBrandFormCommand { get; set; }
        // Command to clear filter textbox
        public RelayCommand ClearFilterCommand { get; set; }

        public BrandsTableViewModel(ILoadDataService loadDataService,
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
            Mediator.Instance.UserAuthenticated += OnUserAuthenticated;

            OpenAddBrandFormCommand = new RelayCommand(o => _modalNavigation.ShowModal<AddBrandFormViewModel>(320, 600), o => true);
            OpenEditBrandFormCommand = new RelayCommand(o => OpenEditBrandForm(), o => SelectedBrand != null);
            OpenDeleteBrandFormCommand = new RelayCommand(o => OpenDeleteBrandForm(), o => SelectedBrand != null);
            ClearFilterCommand = new RelayCommand(o => Filter = null, o => Filter != null);

            _ = LoadBrandsAsync();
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

        private async Task LoadBrandsAsync()
        {
            var brandsList = await _loadDataService.GetCarBrandsAsync();
            Brands = new ObservableCollection<Car_brand>(brandsList);
            _brandsStore = Brands;

            IsEmpty = !Brands.Any();
        }

        private async Task FilterBrandsAsync()
        {
            var filteredBrands = await Task.Run(() => _brandsStore.AsEnumerable());

            filteredBrands = await Task.Run(() => _filterService.ApplyBrandsFilter(filteredBrands, Filter));

            Brands = new ObservableCollection<Car_brand>(filteredBrands);

            IsEmpty = !Brands.Any();
        }

        private void OpenEditBrandForm()
        {
            if (SelectedBrand == null) return;

            var editViewModel = new EditBrandFormViewModel(_modalNavigation, _updateDataService)
            {
                BrandCode = SelectedBrand.Brand_code,
                BrandName = SelectedBrand.Brand_name,
                Country = SelectedBrand.Country,
                Website = SelectedBrand.Website
            };

            _modalNavigation.ShowModal(320, 600, editViewModel);
        }

        private void OpenDeleteBrandForm()
        {
            if (SelectedBrand == null) return;

            var deleteViewModel = new DeleteFormViewModel(_modalNavigation, _deleteDataService)
            {
                BrandToDelete = SelectedBrand,
                Message = "Ви впевнені, що хочете видалити цю марку автомобіля?"
            };

            _modalNavigation.ShowModal(200, 300, deleteViewModel);
        }

        private async void OnModalClosed(object sender, EventArgs e)
        {
            await LoadBrandsAsync();
        }
    }
}
