using System.Collections.ObjectModel;
using TechStationIMS.WPF.Core;
using TechStationIMS.WPF.MVVM.Model;
using TechStationIMS.WPF.Services;

namespace TechStationIMS.WPF.MVVM.ViewModel.Modal
{
    public class EditPartFormViewModel : Core.ViewModel
    {
        private readonly IModalNavigationService _modalNavigation;
        private readonly ILoadDataService _loadDataService;
        private readonly ICodeByNameService _codeByNameService;
        private readonly IUpdateDataService _updateDataService;
        private string _partCode;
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
        public string PartCode
        {
            get => _partCode;
            set
            {
                _partCode = value;
                OnPropertyChanged(nameof(PartCode));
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
        public ObservableCollection<Part_category> PartCategories { get; set; }
        public ObservableCollection<Car_brand> CarBrands { get; set; }
        public ObservableCollection<Part_manufacturer> PartManufacturers { get; set; }
        public RelayCommand EditPartCommand { get; private set; }
        public RelayCommand CancelEditCommand { get; private set; }
        public RelayCommand AddBrandCommand { get; set; }
        public RelayCommand ClearBrandsCommand { get; set; }

        public EditPartFormViewModel(IModalNavigationService modalNavigation,
                                     IUpdateDataService updateDataService,
                                     ILoadDataService loadDataService,
                                     ICodeByNameService codeByNameService)
        {
            _modalNavigation = modalNavigation;
            _updateDataService = updateDataService;
            _loadDataService = loadDataService;
            _codeByNameService = codeByNameService;

            EditPartCommand = new RelayCommand(async o => await EditPartAsync(), o => true);
            CancelEditCommand = new RelayCommand(o => CloseModal(), o => true);
            AddBrandCommand = new RelayCommand(o => AddBrand(), o => SelectedBrand != null);
            ClearBrandsCommand = new RelayCommand(o => PartBrands = null, o => true);

            PartCategories = new ObservableCollection<Part_category>();
            CarBrands = new ObservableCollection<Car_brand>();
            PartManufacturers = new ObservableCollection<Part_manufacturer>();

            _ = LoadComboBoxDataAsync();
        }

        private async Task EditPartAsync()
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

                Part updatedPart = new Part(
                    PartCode,
                    SKUCode,
                    PartName,
                    await _codeByNameService.GetCategoryCodeByName(SelectedCategory),
                    PartDescription,
                    PartBrands,
                    await _codeByNameService.GetManufacturerCodeByName(SelectedManufacturer)
                );

                await _updateDataService.UpdatePartAsync(updatedPart);

                _modalNavigation.ShowMessage<SuccessMessageViewModel>(200, 270, "Запчастину успішно оновлено!");

                CloseModal();
            }
            catch (Exception ex)
            {
                _modalNavigation.ShowMessage<ErrorMessageViewModel>(250, 400, $"Не вдалося оновити запчастину: {ex.Message}");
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
    }
}
