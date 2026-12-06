using TechStationIMS.WPF.Core;
using TechStationIMS.WPF.MVVM.Model;
using TechStationIMS.WPF.Services;

namespace TechStationIMS.WPF.MVVM.ViewModel.Modal
{
    public class AddBrandFormViewModel : Core.ViewModel
    {
        private readonly IModalNavigationService _modalNavigation;
        private readonly IAddDataService _addDataService;
        private readonly IGenerateCodeService _generateCodeService;
        private string _brandName;
        private string _country;
        private string _website;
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
        public string BrandName
        {
            get => _brandName;
            set
            {
                _brandName = value;
                OnPropertyChanged(nameof(BrandName));
            }
        }
        public string Country
        {
            get => _country;
            set
            {
                _country = value;
                OnPropertyChanged(nameof(Country));
            }
        }
        public string Website
        {
            get => _website;
            set
            {
                _website = value;
                OnPropertyChanged(nameof(Website));
            }
        }

        public RelayCommand CancelAddCommand { get; set; }
        public RelayCommand AddBrandCommand { get; set; }

        public AddBrandFormViewModel(IModalNavigationService modalNavigation,
                                     IAddDataService addDataService,
                                     IGenerateCodeService generateCodeService)
        {
            _modalNavigation = modalNavigation;
            _addDataService = addDataService;
            _generateCodeService = generateCodeService;

            CancelAddCommand = new RelayCommand(o => CloseModal(), o => true);
            AddBrandCommand = new RelayCommand(async o => await AddBrandAsync(), o => true);
        }

        private async Task AddBrandAsync()
        {
            try
            {
                IsOverlayVisible = true;

                var requiredFields = new (string FieldValue, string FieldName)[]
                {
                    (BrandName, "Назва"),
                    (Country, "Країна"),
                    (Website, "Веб-сайт")
                };

                foreach (var (value, name) in requiredFields)
                {
                    if (string.IsNullOrWhiteSpace(value))
                    {
                        _modalNavigation.ShowMessage<ErrorMessageViewModel>(250, 400, $"Поле '{name}' є обов'язковим.");
                        return;
                    }
                }

                string brandCode = await _generateCodeService.GenerateCarBrandCodeAsync();

                var newBrand = new Car_brand(
                    brandCode,
                    BrandName,
                    Country,
                    Website
                );

                await _addDataService.AddBrandAsync(newBrand);

                BrandName = "";
                Country = "";
                Website = "";

                _modalNavigation.ShowMessage<SuccessMessageViewModel>(200, 270, "Марку автомобіля успішно додано!");
            }
            catch (Exception ex)
            {
                _modalNavigation.ShowMessage<ErrorMessageViewModel>(250, 400, $"Не вдалося додати марку автомобіля: {ex.Message}");
            }
            finally
            {
                IsOverlayVisible = false;
            }
        }

        private void CloseModal()
        {
            BrandName = string.Empty;
            Country = string.Empty;
            Website = string.Empty;

            _modalNavigation.CloseModal();
        }
    }
}
