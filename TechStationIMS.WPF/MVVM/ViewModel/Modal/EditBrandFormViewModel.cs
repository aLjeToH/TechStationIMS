using TechStationIMS.WPF.Core;
using TechStationIMS.WPF.MVVM.Model;
using TechStationIMS.WPF.Services;

namespace TechStationIMS.WPF.MVVM.ViewModel.Modal
{
    public class EditBrandFormViewModel : Core.ViewModel
    {
        private readonly IModalNavigationService _modalNavigation;
        private readonly IUpdateDataService _updateDataService;
        private string _brandCode;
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
        public string BrandCode
        {
            get => _brandCode;
            set
            {
                _brandCode = value;
                OnPropertyChanged(nameof(BrandCode));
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

        public RelayCommand CancelEditCommand { get; set; }
        public RelayCommand EditBrandCommand { get; set; }

        public EditBrandFormViewModel(IModalNavigationService modalNavigation,
                                      IUpdateDataService updateDataService)
        {
            _modalNavigation = modalNavigation;
            _updateDataService = updateDataService;

            CancelEditCommand = new RelayCommand(o => CloseModal(), o => true);
            EditBrandCommand = new RelayCommand(async o => await EditBrandAsync(), o => true);
        }

        private async Task EditBrandAsync()
        {
            try
            {
                IsOverlayVisible = true;

                var requiredFields = new (string FieldValue, string FieldName)[]
                {
                    (BrandName, "Марка авто"),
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

                var updatedBrand = new Car_brand(
                    BrandCode,
                    BrandName,
                    Country,
                    Website
                );

                await _updateDataService.UpdateCarBrandAsync(updatedBrand);

                BrandName = "";
                Country = "";
                Website = "";

                _modalNavigation.ShowMessage<SuccessMessageViewModel>(200, 270, "Марку автомобіля успішно оновлено!");

                CloseModal();
            }
            catch (Exception ex)
            {
                _modalNavigation.ShowMessage<ErrorMessageViewModel>(250, 400, $"Не вдалося оновити марку автомобіля: {ex.Message}");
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
