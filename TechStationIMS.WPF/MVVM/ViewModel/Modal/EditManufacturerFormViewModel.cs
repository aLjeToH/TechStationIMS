using TechStationIMS.WPF.Core;
using TechStationIMS.WPF.MVVM.Model;
using TechStationIMS.WPF.Services;

namespace TechStationIMS.WPF.MVVM.ViewModel.Modal
{
    public class EditManufacturerFormViewModel : Core.ViewModel
    {
        private readonly IModalNavigationService _modalNavigation;
        private readonly IUpdateDataService _updateDataService;
        private string _manufacturerCode;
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
        public string ManufacturerCode
        {
            get => _manufacturerCode;
            set
            {
                _manufacturerCode = value;
                OnPropertyChanged(nameof(ManufacturerCode));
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

        public RelayCommand CancelEditCommand { get; set; }
        public RelayCommand EditManufacturerCommand { get; set; }

        public EditManufacturerFormViewModel(IModalNavigationService modalNavigation,
                                             IUpdateDataService updateDataService)
        {
            _modalNavigation = modalNavigation;
            _updateDataService = updateDataService;

            CancelEditCommand = new RelayCommand(o => CloseModal(), o => true);
            EditManufacturerCommand = new RelayCommand(async o => await EditManufacturerAsync(), o => true);
        }

        private async Task EditManufacturerAsync()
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

                var updatedManufacturer = new Part_manufacturer(
                    ManufacturerCode,
                    ManufacturerName,
                    Country,
                    Website,
                    Email
                );

                await _updateDataService.UpdatePartManufacturerAsync(updatedManufacturer);

                ManufacturerName = "";
                Country = "";
                Website = "";
                Email = "";

                _modalNavigation.ShowMessage<SuccessMessageViewModel>(200, 270, "Виробника успішно оновлено!");

                CloseModal();
            }
            catch (Exception ex)
            {
                _modalNavigation.ShowMessage<ErrorMessageViewModel>(250, 400, $"Не вдалося оновити виробника: {ex.Message}");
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
