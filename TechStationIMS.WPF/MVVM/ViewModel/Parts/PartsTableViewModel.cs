using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using System.Windows.Input;
using TechStationIMS.WPF.Core;
using TechStationIMS.WPF.MVVM.Model;
using TechStationIMS.WPF.MVVM.ViewModel.Modal;
using TechStationIMS.WPF.Services;
using TechStationIMS.WPF.View.Windows;

namespace TechStationIMS.WPF.MVVM.ViewModel.Parts
{
    public class PartsTableViewModel : Core.ViewModel
    {
        private readonly IModalNavigationService _modalNavigation;
        private readonly ILoadDataService _loadDataService;
        private readonly IFilterService _filterService;
        private readonly ICodeByNameService _codeByNameService;
        private readonly IUpdateDataService _updateDataService;
        private readonly IDeleteDataService _deleteDataService;
        private readonly IModalNavigationService _modalNavigationService;
        private readonly IGenerateCodeService _generateCodeService;
        private ObservableCollection<Part> _parts = new ObservableCollection<Part>();
        private ObservableCollection<Part> _partsStore = new ObservableCollection<Part>();
        private ObservableCollection<Part_category> _categories = new ObservableCollection<Part_category>();
        private ObservableCollection<Car_brand> _brands = new ObservableCollection<Car_brand>();
        private ObservableCollection<Part_manufacturer> _manufacturers = new ObservableCollection<Part_manufacturer>();
        private string _filter;
        private bool _isEmpty;
        private bool _isAddButtonVisible;
        private bool _isAddImageButtonVisible;
        private bool _isEditButtonVisible;
        private bool _isDeleteButtonVisible;
        private bool _isFilterPanelVisible;
        private double _filterPanelWidth;
        private Part _selectedPart;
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
        public bool IsAddButtonVisible
        {
            get => _isAddButtonVisible;
            set
            {
                _isAddButtonVisible = value;
                OnPropertyChanged(nameof(IsAddButtonVisible));
            }
        }
        public bool IsAddImageButtonVisible
        {
            get => _isAddImageButtonVisible;
            set
            {
                _isAddImageButtonVisible = value;
                OnPropertyChanged(nameof(IsAddImageButtonVisible));
            }
        }
        public bool IsEditButtonVisible
        {
            get => _isEditButtonVisible;
            set
            {
                _isEditButtonVisible = value;
                OnPropertyChanged(nameof(IsEditButtonVisible));
            }
        }
        public bool IsDeleteButtonVisible
        {
            get => _isDeleteButtonVisible;
            set
            {
                _isDeleteButtonVisible = value;
                OnPropertyChanged(nameof(IsDeleteButtonVisible));
            }
        }
        public ObservableCollection<Part> Parts
        {
            get => _parts;
            set
            {
                _parts = value;
                OnPropertyChanged(nameof(Parts));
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
        public ObservableCollection<Part_category> Categories
        {
            get => _categories;
            set
            {
                _categories = value;
                OnPropertyChanged(nameof(Categories));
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
        public ObservableCollection<Part_manufacturer> Manufacturers
        {
            get => _manufacturers;
            set
            {
                _manufacturers = value;
                OnPropertyChanged(nameof(Manufacturers));
            }
        }
        public Part SelectedPart
        {
            get => _selectedPart;
            set
            {
                _selectedPart = value;
                OnPropertyChanged(nameof(SelectedPart));
                CommandManager.InvalidateRequerySuggested();
            }
        }

        // Command to open the Add Part Form
        public RelayCommand OpenAddPartFormCommand { get; set; }
        // Command to open the Edit Part Form
        public RelayCommand OpenEditPartFormCommand { get; set; }
        // Command to open the Delete Part Form
        public RelayCommand OpenDeletePartFormCommand { get; set; }
        // Command to toggle filter panel visibility
        public RelayCommand ToggleFilterPanelCommand { get; set; }
        // Command to multiple filter
        public RelayCommand FilterPartsCommand { get; set; }
        // Command to cancel multiple filter
        public RelayCommand CancelFilterPartsCommand { get; set; }
        // Command to view part in warehouse
        public RelayCommand ViewDetailsCommand { get; set; }
        // Command to view part in warehouse
        public RelayCommand AddImageCommand { get; set; }
        // Command to clear filter textbox
        public RelayCommand ClearFilterCommand { get; set; }

        public PartsTableViewModel(ILoadDataService loadDataService,
                                   IFilterService filterService,
                                   IModalNavigationService modalNavigation,
                                   ICodeByNameService codeByNameService,
                                   IUpdateDataService updateDataService,
                                   IDeleteDataService deleteDataService,
                                   IModalNavigationService modalNavigationService,
                                   IGenerateCodeService generateCodeService)
        {
            _modalNavigation = modalNavigation;
            _loadDataService = loadDataService;
            _filterService = filterService;
            _codeByNameService = codeByNameService;
            _updateDataService = updateDataService;
            _deleteDataService = deleteDataService;
            _modalNavigationService = modalNavigationService;
            _generateCodeService = generateCodeService;

            _modalNavigation.ModalClosed += OnModalClosed;
            Mediator.Instance.SelectedPartChanged += OnSelectedChanged;
            Mediator.Instance.UserAuthenticated += OnUserAuthenticated;

            OpenAddPartFormCommand = new RelayCommand(o => _modalNavigation.ShowModal<AddPartFormViewModel>(530, 650), o => true);
            ToggleFilterPanelCommand = new RelayCommand(o => ToggleFilterPanel(), o => true);
            FilterPartsCommand = new RelayCommand(o => FilterPartsAsync(), o => true);
            CancelFilterPartsCommand = new RelayCommand(o => CancelFilterPartsAsync(), o => true);
            OpenEditPartFormCommand = new RelayCommand(o => OpenEditPartForm(), o => SelectedPart != null);
            OpenDeletePartFormCommand = new RelayCommand(o => OpenDeletePartForm(), o => SelectedPart != null);
            ViewDetailsCommand = new RelayCommand(o => ViewPartDetails(), o => SelectedPart != null);
            AddImageCommand = new RelayCommand(o => AddPartImage(), o => SelectedPart != null);
            ClearFilterCommand = new RelayCommand(o => Filter = null, o => Filter != null);

            _ = LoadPartsAsync();
        }

        private void OnUserAuthenticated(string login)
        {
            if (login == "mechanic")
            {
                IsAddImageButtonVisible = false;
                IsAddButtonVisible = false;
                IsEditButtonVisible = false;
                IsDeleteButtonVisible = false;
            }
            if (login == "operator")
            {
                IsAddImageButtonVisible = true;
                IsAddButtonVisible = true;
                IsEditButtonVisible = true;
                IsDeleteButtonVisible = true;
            }
            if (login == "manager")
            {
                IsAddImageButtonVisible = false;
                IsAddButtonVisible = false;
                IsEditButtonVisible = false;
                IsDeleteButtonVisible = false;
            }
            if (login == "admin")
            {
                IsAddImageButtonVisible = true;
                IsAddButtonVisible = true;
                IsEditButtonVisible = true;
                IsDeleteButtonVisible = true;
            }
        }

        private void OnSelectedChanged(string PartName)
        {
            Filter = PartName;
        }

        private void ViewPartDetails()
        {
            Mediator.Instance.ChangeSelectedPartStock(SelectedPart.SKU_code);
            Mediator.Instance.ChangeMenuButton("Warehouse");
            Mediator.Instance.PartsWarehouseChangeTabButton("Parts", "WarehouseStockTable");
        }

        private async Task LoadPartsAsync()
        {
            var partsList = await _loadDataService.GetPartsWithImageAsync();
            Parts = new ObservableCollection<Part>(partsList);
            _partsStore = Parts;

            IsEmpty = !Parts.Any();
        }

        private async Task AddPartImage()
        {
            var mainWindow = Application.Current.Windows.OfType<MainWindow>().FirstOrDefault();
            mainWindow?.ShowOverlay();

            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image files (*.png;*.jpeg;*.jpg)|*.png;*.jpeg;*.jpg|All files (*.*)|*.*";
            openFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);

            if (openFileDialog.ShowDialog() == true)
            {
                string fileName = openFileDialog.SafeFileName;
                string sourceFilePath = openFileDialog.FileName;

                string basePath = AppDomain.CurrentDomain.BaseDirectory;
                string destinationFolder = Path.Combine(basePath, "Resources", "Images");

                try
                {
                    string destinationFilePath = Path.Combine(destinationFolder, fileName);

                    if (File.Exists(destinationFilePath))
                    {
                        string nameWithoutExt = Path.GetFileNameWithoutExtension(fileName);
                        string extension = Path.GetExtension(fileName);
                        string newName = $"{nameWithoutExt}_{Guid.NewGuid()}{extension}";
                        destinationFilePath = Path.Combine(destinationFolder, newName);
                        fileName = newName;
                    }

                    using (FileStream sourceStream = new FileStream(sourceFilePath, FileMode.Open, FileAccess.Read))
                    {
                        using (FileStream destinationStream = new FileStream(destinationFilePath, FileMode.Create, FileAccess.Write))
                        {
                            await sourceStream.CopyToAsync(destinationStream);
                        }
                    }

                    string partCode = SelectedPart.Part_code;

                    string imageCode = await _generateCodeService.GeneratePartImageCodeAsync();
                    await _updateDataService.UpdatePartImageAsync(imageCode, partCode, fileName);

                    _modalNavigationService.ShowMessage<SuccessMessageViewModel>(200, 300, "Зображення успішно додано!");
                }
                catch (Exception ex)
                {
                    _modalNavigationService.ShowMessage<ErrorMessageViewModel>(200, 300, "Помилка додавання зображення!");
                }
            }

            await LoadPartsAsync();

            mainWindow?.HideOverlay();
        }

        private async Task LoadFiltersAsync()
        {
            var categoriesList = await _loadDataService.GetPartCategoriesAsync();
            Categories = new ObservableCollection<Part_category>(categoriesList);

            var brandsList = await _loadDataService.GetCarBrandsAsync();
            Brands = new ObservableCollection<Car_brand>(brandsList);

            var manufacturersList = await _loadDataService.GetPartManufacturersAsync();
            Manufacturers = new ObservableCollection<Part_manufacturer>(manufacturersList);
        }

        private async Task FilterPartsAsync()
        {
            var filteredParts = await Task.Run(() => _partsStore.AsEnumerable());

            filteredParts = await Task.Run(() => _filterService.ApplyPartsFilter(filteredParts, Categories));
            filteredParts = await Task.Run(() => _filterService.ApplyPartsFilter(filteredParts, Brands));
            filteredParts = await Task.Run(() => _filterService.ApplyPartsFilter(filteredParts, Manufacturers));
            filteredParts = await Task.Run(() => _filterService.ApplyPartsFilter(filteredParts, Filter));

            Parts = new ObservableCollection<Part>(filteredParts);

            IsEmpty = !Parts.Any();
        }

        private async Task CancelFilterPartsAsync()
        {
            await LoadFiltersAsync();
            await FilterPartsAsync();
        }

        private void OpenEditPartForm()
        {
            if (SelectedPart == null) return;

            var editViewModel = new EditPartFormViewModel(_modalNavigation, _updateDataService, _loadDataService, _codeByNameService)
            {
                PartName = SelectedPart.Part_name,
                SKUCode = SelectedPart.SKU_code,
                PartDescription = SelectedPart.Part_description,
                SelectedCategory = SelectedPart.Category_name,
                PartBrands = SelectedPart.Brand_name,
                SelectedManufacturer = SelectedPart.Manufacturer_name,
                PartCode = SelectedPart.Part_code
            };

            _modalNavigation.ShowModal(530, 650, editViewModel);
        }

        private void OpenDeletePartForm()
        {
            if (SelectedPart == null) return;

            var deleteViewModel = new DeleteFormViewModel(_modalNavigation, _deleteDataService)
            {
                PartToDelete = SelectedPart,
                Message = "Ви впевнені, що хочете видалити цю запчастину?"
            };

            _modalNavigation.ShowModal(200, 300, deleteViewModel);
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
