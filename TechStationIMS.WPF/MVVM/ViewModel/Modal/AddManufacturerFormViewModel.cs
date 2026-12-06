using TechStationIMS.WPF.Core;
using TechStationIMS.WPF.MVVM.Model;
using TechStationIMS.WPF.Services;

namespace TechStationIMS.WPF.MVVM.ViewModel.Modal
{
    public class AddManufacturerFormViewModel : Core.ViewModel
    {
        private readonly IModalNavigationService _modalNavigation;
        private readonly IAddDataService _addDataService;
        private readonly IGenerateCodeService _generateCodeService;
        private string _manufacturerName;
        private string _country;
        private string _website;
        private string _email;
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
        public string ManufacturerName
        {
            get => _manufacturerName;
            set
            {
                _manufacturerName = value;
                OnPropertyChanged(nameof(ManufacturerName));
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
        public string Email
        {
            get => _email;
            set
            {
                _email = value;
                OnPropertyChanged(nameof(Email));
            }
        }
        
        public RelayCommand CancelAddCommand { get; set; }
        public RelayCommand AddManufacturerCommand { get; set; }

        public AddManufacturerFormViewModel (IModalNavigationService modalNavigation,
                                             IAddDataService addDataService,
                                             IGenerateCodeService generateCodeService)
        {
            _modalNavigation = modalNavigation;
            _addDataService = addDataService;
            _generateCodeService = generateCodeService;

            CancelAddCommand = new RelayCommand(o => CloseModal(), o => true);
            AddManufacturerCommand = new RelayCommand(async o => await AddManufacturerAsync(), o => true);
        }

        private async Task AddManufacturerAsync()
        {
            try
            {
                IsOverlayVisible = true;

                var requiredFields = new (string FieldValue, string FieldName)[]
                {
                    (ManufacturerName, "Назва"),
                    (Country, "Країна"),
                    (Website, "Веб-сайт"),
                    (Email, "Електронна пошта")
                };

                foreach (var (value, name) in requiredFields)
                {
                    if (string.IsNullOrWhiteSpace(value))
                    {
                        _modalNavigation.ShowMessage<ErrorMessageViewModel>(250, 400, $"Поле '{name}' є обов'язковим.");
                        return;
                    }
                }

                string manufacturerCode = await _generateCodeService.GeneratePartManufacturerCodeAsync();

                var newManufacturer = new Part_manufacturer(
                    manufacturerCode,
                    ManufacturerName,
                    Country,
                    Website,
                    Email
                );

                await _addDataService.AddManufacturerAsync(newManufacturer);

                ManufacturerName = "";
                Country = "";
                Website = "";
                Email = "";

                _modalNavigation.ShowMessage<SuccessMessageViewModel>(200, 270, "Виробника успішно додано!");
            }
            catch (Exception ex)
            {
                _modalNavigation.ShowMessage<ErrorMessageViewModel>(250, 400, $"Не вдалося додати виробника: {ex.Message}");
            }
            finally
            {
                IsOverlayVisible = false;
            }
        }

        private void CloseModal()
        {
            ManufacturerName = string.Empty;
            Country = string.Empty;
            Website = string.Empty;
            Email = string.Empty;

            _modalNavigation.CloseModal();
        }
    }
}
