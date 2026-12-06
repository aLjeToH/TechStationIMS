using System.Collections.ObjectModel;
using TechStationIMS.WPF.Core;
using TechStationIMS.WPF.MVVM.Model;
using TechStationIMS.WPF.Services;

namespace TechStationIMS.WPF.MVVM.ViewModel.Modal
{
    public class AddPartFormViewModel : Core.ViewModel
    {
        private readonly IModalNavigationService _modalNavigation;
        private readonly ILoadDataService _loadDataService;
        private readonly IAddDataService _addDataService;
        private readonly IGenerateCodeService _generateCodeService;
        private readonly ICodeByNameService _codeByNameService;
        public ObservableCollection<Part_category> PartCategories { get; set; }
        public ObservableCollection<Car_brand> CarBrands { get; set; }
        public ObservableCollection<Part_manufacturer> PartManufacturers { get; set; }
        private string _skuCode;
        private string _partName;
        private string _partDescription;
        private string _selectedCategory;
        private string _partBrands;
        private string _selectedBrand;
        private string _selectedManufacturer;
        private bool _isOverlayVisible;
        public bool IsOverlayVisible
        {
            get => _isOverlayVisible;
            set
            {
                _isOverlayVisible = value;
                OnPropertyChanged(nameof(IsOverlayVisible));
            }
        }
        public string SKUCode
        {
            get => _skuCode;
            set
            {
                _skuCode = value;
                OnPropertyChanged(nameof(SKUCode));
            }
        }
        public string PartName
        {
            get => _partName;
            set
            {
                _partName = value;
                OnPropertyChanged(nameof(PartName));
            }
        }
        public string PartDescription
        {
            get => _partDescription;
            set
            {
                _partDescription = value;
                OnPropertyChanged(nameof(PartDescription));
            }
        }
        public string SelectedCategory
        {
            get => _selectedCategory;
            set
            {
                _selectedCategory = value;
                OnPropertyChanged(nameof(SelectedCategory));
            }
        }
        public string PartBrands
        {
            get => _partBrands;
            set
            {
                _partBrands = value;
                OnPropertyChanged(nameof(PartBrands));
            }
        }
        public string SelectedBrand
        {
            get => _selectedBrand;
            set
            {
                _selectedBrand = value;
                OnPropertyChanged(nameof(SelectedBrand));
            }
        }
        public string SelectedManufacturer
        {
            get => _selectedManufacturer;
            set
            {
                _selectedManufacturer = value;
                OnPropertyChanged(nameof(SelectedManufacturer));
            }
        }
        public RelayCommand CancelAddCommand { get; set; }
        public RelayCommand AddPartCommand { get; set; }
        public RelayCommand AddBrandCommand { get; set; }
        public RelayCommand ClearBrandsCommand { get; set; }

        public AddPartFormViewModel(IModalNavigationService modalNavigation,
                                    IAddDataService addDataService,
                                    ILoadDataService loadDataService,
                                    IGenerateCodeService generateCodeService,
                                    ICodeByNameService codeByNameService)
        {
            _modalNavigation = modalNavigation;
            _loadDataService = loadDataService;
            _addDataService = addDataService;
            _generateCodeService = generateCodeService;
            _codeByNameService = codeByNameService;

            CancelAddCommand = new RelayCommand(o => CloseModal(), o => true);
            AddPartCommand = new RelayCommand(async o => await AddPartAsync(), o => true);
            AddBrandCommand = new RelayCommand(o => AddBrand(), o => SelectedBrand != null);
            ClearBrandsCommand = new RelayCommand(o => PartBrands = null, o => true);

            PartCategories = new ObservableCollection<Part_category>();
            CarBrands = new ObservableCollection<Car_brand>();
            PartManufacturers = new ObservableCollection<Part_manufacturer>();

            _modalNavigation.ModalOpened += OnModalOpened;

            _ = LoadComboBoxDataAsync();
        }

        private async Task AddPartAsync()
        {
            try
            {
                IsOverlayVisible = true;

                var requiredFields = new (string FieldValue, string FieldName)[]
                {
                    (SKUCode, "Артикул"),
                    (PartName, "Назва"),
                    (PartDescription, "Опис"),
                    (SelectedCategory, "Категорія"),
                    (PartBrands, "Марка авто"),
                    (SelectedManufacturer, "Виробник")
                };

                foreach (var (value, name) in requiredFields)
                {
                    if (string.IsNullOrWhiteSpace(value))
                    {
                        _modalNavigation.ShowMessage<ErrorMessageViewModel>(250, 400, $"Поле '{name}' є обов'язковим.");
                        return;
                    }
                }

                var newPart = new Part(
                    await _generateCodeService.GeneratePartCodeAsync(),
                    SKUCode,
                    PartName,
                    await _codeByNameService.GetCategoryCodeByName(SelectedCategory),
                    PartDescription,
                    PartBrands,
                    await _codeByNameService.GetManufacturerCodeByName(SelectedManufacturer)
                );

                await _addDataService.AddPartAsync(newPart);

                SKUCode = "";
                PartName = "";
                SelectedCategory = "";
                PartDescription = "";
                PartBrands = "";
                SelectedBrand = "";
                SelectedManufacturer = "";

                _modalNavigation.ShowMessage<SuccessMessageViewModel>(200, 270, "Запчастину успішно додано!");
            }
            catch (Exception ex)
            {
                _modalNavigation.ShowMessage<ErrorMessageViewModel>(250, 400, $"Не вдалося додати запчастину: {ex.Message}");
            }
            finally
            {
                IsOverlayVisible = false;
            }
        }

        private void AddBrand()
        {
            if (string.IsNullOrWhiteSpace(SelectedBrand))
                return;

            var selected = SelectedBrand.Trim();

            var existingBrands = PartBrands?
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(b => b.Trim())
                .ToList() ?? new List<string>();

            if (!existingBrands.Contains(selected, StringComparer.OrdinalIgnoreCase))
            {
                existingBrands.Add(selected);
                PartBrands = string.Join(", ", existingBrands);
            }

            SelectedBrand = null;
        }

        private void CloseModal()
        {
            SKUCode = string.Empty;
            PartName = string.Empty;
            PartDescription = string.Empty;
            SelectedCategory = string.Empty;
            PartBrands = string.Empty;
            SelectedBrand = string.Empty;
            SelectedManufacturer = string.Empty;

            _modalNavigation.CloseModal();
        }

        private async Task LoadComboBoxDataAsync()
        {
            var categories = await _loadDataService.GetPartCategoriesAsync();
            PartCategories.Clear();
            foreach (var category in categories)
            {
                PartCategories.Add(category);
            }

            var brands = await _loadDataService.GetCarBrandsAsync();
            CarBrands.Clear();
            foreach (var brand in brands)
            {
                CarBrands.Add(brand);
            }

            var manufacturers = await _loadDataService.GetPartManufacturersAsync();
            PartManufacturers.Clear();
            foreach (var manufacturer in manufacturers)
            {
                PartManufacturers.Add(manufacturer);
            }
        }

        private async void OnModalOpened(object sender, EventArgs e)
        {
            await LoadComboBoxDataAsync();
        }
    }
}
