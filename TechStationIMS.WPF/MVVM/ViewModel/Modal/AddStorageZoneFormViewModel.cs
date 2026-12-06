using TechStationIMS.WPF.Core;
using TechStationIMS.WPF.MVVM.Model;
using TechStationIMS.WPF.Services;

namespace TechStationIMS.WPF.MVVM.ViewModel.Modal
{
    public class AddStorageZoneFormViewModel : Core.ViewModel
    {
        private readonly IModalNavigationService _modalNavigation;
        private readonly IAddDataService _addDataService;
        private readonly IGenerateCodeService _generateCodeService;
        private string _zoneName;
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
        public string ZoneName
        {
            get => _zoneName;
            set
            {
                _zoneName = value;
                OnPropertyChanged(nameof(ZoneName));
            }
        }

        public RelayCommand CancelAddCommand { get; set; }
        public RelayCommand AddZoneCommand { get; set; }

        public AddStorageZoneFormViewModel(IModalNavigationService modalNavigation,
                                           IAddDataService addDataService,
                                           IGenerateCodeService generateCodeService)
        {
            _modalNavigation = modalNavigation;
            _addDataService = addDataService;
            _generateCodeService = generateCodeService;

            CancelAddCommand = new RelayCommand(o => CloseModal(), o => true);
            AddZoneCommand = new RelayCommand(async o => await AddZoneAsync(), o => true);
        }

        private async Task AddZoneAsync()
        {
            try
            {
                IsOverlayVisible = true;

                var requiredFields = new (string FieldValue, string FieldName)[]
                {
                    (ZoneName, "Назва")
                };

                foreach (var (value, name) in requiredFields)
                {
                    if (string.IsNullOrWhiteSpace(value))
                    {
                        _modalNavigation.ShowMessage<ErrorMessageViewModel>(250, 400, $"Поле '{name}' є обов'язковим.");
                        return;
                    }
                }

                string zoneCode = await _generateCodeService.GenerateStorageZoneCodeAsync();

                var newZone = new Storage_zone(
                    zoneCode,
                    ZoneName
                );

                await _addDataService.AddZoneAsync(newZone);

                ZoneName = "";

                _modalNavigation.ShowMessage<SuccessMessageViewModel>(200, 270, "Складську зону успішно додано!");
            }
            catch (Exception ex)
            {
                _modalNavigation.ShowMessage<ErrorMessageViewModel>(250, 400, $"Не вдалося додати складську зону: {ex.Message}");
            }
            finally
            {
                IsOverlayVisible = false;
            }
        }

        private void CloseModal()
        {
            ZoneName = string.Empty;

            _modalNavigation.CloseModal();
        }
    }
}
